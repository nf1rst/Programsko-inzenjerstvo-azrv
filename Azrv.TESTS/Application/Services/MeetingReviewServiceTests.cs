using AutoMapper;
using NSubstitute;
using prog_ing_azrv.Server.DTOs.Reviews;
using prog_ing_azrv.Server.Exceptions;
using prog_ing_azrv.Server.Implementations.Services;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Models;
using prog_ing_azrv.Server.Models.M2N;
using System;
using System.Collections.Generic;
using System.Text;

namespace Azrv.TESTS.Services
{
    public class MeetingReviewServiceTests
    {
        private readonly IUnitOfWork uow = Substitute.For<IUnitOfWork>();
        private readonly IMapper mapper = Substitute.For<IMapper>();
        private readonly IMeetingReviewRepo reviewRepo = Substitute.For<IMeetingReviewRepo>(); // ADJUST name
        private readonly IMeetingRepo meetingRepo = Substitute.For<IMeetingRepo>();             // ADJUST name
        private readonly MeetingReviewService meetingReviewService;
        private const string RequesterId = "requester";
        private const string OwnerId = "owner";
        public MeetingReviewServiceTests()
        {
            uow.MeetingReviews.Returns(reviewRepo);
            uow.Meetings.Returns(meetingRepo);
            meetingReviewService = new MeetingReviewService(uow, mapper);
        }
        private static Meeting BuildMeeting(MeetingStatus status) => new()
        {
            Id = 7,
            MeetingStatus = status,
            MeetingRequest = new MeetingRequest
            {
                RequesterID = RequesterId,
                Advertisement = new Advertisement
                {
                    UserSkill = new UserSkill { UserID = OwnerId }
                }
            }
        };

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(6)]
        public async Task CreateReviewAsync_InvalidGrade_ReturnsInvalid(int grade)
        {
            var result = await meetingReviewService.CreateReviewAsync(RequesterId,
                new ManipulateMeetingReviewDTO { MeetingId = 7, Grade = grade });

            Assert.Equal(ReviewResult.Invalid, result);
            await meetingRepo.DidNotReceiveWithAnyArgs().GetByIdWithDetailsAsync(default);
        }
        [Fact]
        public async Task CreateReviewAsync_MeetingNotFound_ReturnsNotFound()
        {
            meetingRepo.GetByIdWithDetailsAsync(7).Returns(Task.FromResult<Meeting?>(null));

            var result = await meetingReviewService.CreateReviewAsync(RequesterId,
                new ManipulateMeetingReviewDTO { MeetingId = 7, Grade = 5 });

            Assert.Equal(ReviewResult.NotFound, result);
        }

        [Fact]
        public async Task CreateReviewAsync_UserNotParticipant_ReturnsForbidden()
        {
            meetingRepo.GetByIdWithDetailsAsync(7).Returns(BuildMeeting(MeetingStatus.Done));

            var result = await meetingReviewService.CreateReviewAsync("stranger",
                new ManipulateMeetingReviewDTO { MeetingId = 7, Grade = 5 });

            Assert.Equal(ReviewResult.Forbidden, result);
            await reviewRepo.DidNotReceiveWithAnyArgs().InsertMeetingAsync(default!);
        }
        [Fact]
        public async Task CreateReviewAsync_MeetingNotDone_ReturnsNotFinished()
        {
            meetingRepo.GetByIdWithDetailsAsync(7).Returns(BuildMeeting(MeetingStatus.Active));

            var result = await meetingReviewService.CreateReviewAsync(RequesterId,
                new ManipulateMeetingReviewDTO { MeetingId = 7, Grade = 5 });

            Assert.Equal(ReviewResult.NotFinished, result);
            await reviewRepo.DidNotReceiveWithAnyArgs().InsertMeetingAsync(default!);
        }
        [Fact]
        public async Task CreateReviewAsync_AlreadyReviewed_ReturnsDuplicate()
        {
            meetingRepo.GetByIdWithDetailsAsync(7).Returns(BuildMeeting(MeetingStatus.Done));
            reviewRepo.ExistsAsync(7, RequesterId).Returns(true);

            var result = await meetingReviewService.CreateReviewAsync(RequesterId,
                new ManipulateMeetingReviewDTO { MeetingId = 7, Grade = 5 });

            Assert.Equal(ReviewResult.Duplicate, result);
            await reviewRepo.DidNotReceiveWithAnyArgs().InsertMeetingAsync(default!);
            await uow.DidNotReceive().SaveChangesAsync();
        }
        [Fact]
        public async Task CreateReviewAsync_RequesterReviews_ReviewsOwner()
        {
            meetingRepo.GetByIdWithDetailsAsync(7).Returns(BuildMeeting(MeetingStatus.Done));
            reviewRepo.ExistsAsync(7, RequesterId).Returns(false);

            var result = await meetingReviewService.CreateReviewAsync(RequesterId,
                new ManipulateMeetingReviewDTO { MeetingId = 7, Grade = 4, Description = "good" });

            Assert.Equal(ReviewResult.Success, result);
            await reviewRepo.Received(1).InsertMeetingAsync(Arg.Is<MeetingReview>(r =>
                r.MeetingId == 7 &&
                r.ReviewerID == RequesterId &&
                r.ReviewedUserID == OwnerId &&
                r.Grade == 4 &&
                r.Description == "good"));
            await uow.Received(1).SaveChangesAsync();
        }
        [Fact]
        public async Task CreateReviewAsync_OwnerReviews_ReviewsRequester()
        {
            meetingRepo.GetByIdWithDetailsAsync(7).Returns(BuildMeeting(MeetingStatus.Done));
            reviewRepo.ExistsAsync(7, OwnerId).Returns(false);

            var result = await meetingReviewService.CreateReviewAsync(OwnerId,
                new ManipulateMeetingReviewDTO { MeetingId = 7, Grade = 1 });

            Assert.Equal(ReviewResult.Success, result);
            await reviewRepo.Received(1).InsertMeetingAsync(Arg.Is<MeetingReview>(r =>
                r.ReviewerID == OwnerId && r.ReviewedUserID == RequesterId));
        }
        [Theory]
        [InlineData(1)]
        [InlineData(5)]
        public async Task CreateReviewAsync_BoundaryGrades_AreAccepted(int grade)
        {
            meetingRepo.GetByIdWithDetailsAsync(7).Returns(BuildMeeting(MeetingStatus.Done));

            var result = await meetingReviewService.CreateReviewAsync(RequesterId,
                new ManipulateMeetingReviewDTO { MeetingId = 7, Grade = grade });

            Assert.Equal(ReviewResult.Success, result);
        }
        [Fact]
        public async Task DeleteMeetingReview_NotFound_Throws()
        {
            reviewRepo.GetMeetingByIdAsync(3).Returns(Task.FromResult<MeetingReview?>(null));

            var ex = await Assert.ThrowsAsync<NoSuchInstanceException>(() => meetingReviewService.DeleteMeetingReview(3));

            Assert.Contains("3", ex.Message);
            await uow.DidNotReceive().SaveChangesAsync();
        }
        [Fact]
        public async Task DeleteMeetingReview_Found_DeletesAndSaves()
        {
            var review = new MeetingReview { Id = 3 };
            reviewRepo.GetMeetingByIdAsync(3).Returns(review);

            await meetingReviewService.DeleteMeetingReview(3);

            await reviewRepo.Received(1).DeleteMeetingAsync(review);
            await uow.Received(1).SaveChangesAsync();
        }
        [Fact]
        public async Task DeleteReviewAsync_NotFound_ReturnsNotFound()
        {
            reviewRepo.GetMeetingByIdAsync(3).Returns(Task.FromResult<MeetingReview?>(null));

            Assert.Equal(ReviewResult.NotFound, await meetingReviewService.DeleteReviewAsync("u1", false, 3));
        }

        [Fact]
        public async Task DeleteReviewAsync_NotAuthorAndNotAdmin_ReturnsForbidden()
        {
            reviewRepo.GetMeetingByIdAsync(3).Returns(new MeetingReview { ReviewerID = "author" });

            var result = await meetingReviewService.DeleteReviewAsync("other", false, 3);

            Assert.Equal(ReviewResult.Forbidden, result);
            await reviewRepo.DidNotReceiveWithAnyArgs().DeleteMeetingAsync(default!);
            await uow.DidNotReceive().SaveChangesAsync();
        }

        [Fact]
        public async Task DeleteReviewAsync_Author_Deletes()
        {
            var review = new MeetingReview { ReviewerID = "author" };
            reviewRepo.GetMeetingByIdAsync(3).Returns(review);

            var result = await meetingReviewService.DeleteReviewAsync("author", false, 3);

            Assert.Equal(ReviewResult.Success, result);
            await reviewRepo.Received(1).DeleteMeetingAsync(review);
            await uow.Received(1).SaveChangesAsync();
        }

        [Fact]
        public async Task DeleteReviewAsync_Admin_CanDeleteAnyReview()
        {
            var review = new MeetingReview { ReviewerID = "author" };
            reviewRepo.GetMeetingByIdAsync(3).Returns(review);

            var result = await meetingReviewService.DeleteReviewAsync("admin", true, 3);

            Assert.Equal(ReviewResult.Success, result);
            await reviewRepo.Received(1).DeleteMeetingAsync(review);
        }
        [Fact]
        public async Task GetAboutUserAsync_MapsFieldsManually()
        {
            var created = new DateTime(2026, 1, 2);
            reviewRepo.GetAboutUserAsync("u1").Returns(new List<MeetingReview>
            {
                new()
                {
                    Id = 1, MeetingId = 7, Grade = 5, Description = "great", CreatedAt = created,
                    Reviewer = new User { UserName = "ana" }                       // ADJUST
                }
            });

            var result = await meetingReviewService.GetAboutUserAsync("u1");

            var dto = Assert.Single(result);
            Assert.Equal(1, dto.Id);
            Assert.Equal(7, dto.MeetingId);
            Assert.Equal("ana", dto.ReviewerName);
            Assert.Equal(5, dto.Grade);
            Assert.Equal("great", dto.Description);
            Assert.Equal(created, dto.CreatedAt);
        }
        [Fact]
        public async Task GetAboutUserAsync_NullReviewerUserName_BecomesEmptyString()
        {
            reviewRepo.GetAboutUserAsync("u1").Returns(new List<MeetingReview>
            {
                new() { Reviewer = new User { UserName = null } }
            });

            var result = await meetingReviewService.GetAboutUserAsync("u1");

            Assert.Equal("", result.Single().ReviewerName);
        }

        [Fact]
        public async Task GetAboutUserAsync_NoReviews_ReturnsEmptyList()
        {
            reviewRepo.GetAboutUserAsync("u1").Returns(new List<MeetingReview>());

            Assert.Empty(await meetingReviewService.GetAboutUserAsync("u1"));
        }
        [Fact]
        public async Task GetAllMeetings_ReturnsMappedCollection()
        {
            var entities = new List<MeetingReview> { new(), new() };
            var expected = new List<MeetingReviewDTO> { new(), new() };
            reviewRepo.GetAllMeetingsAsync().Returns(entities);
            mapper.Map<ICollection<MeetingReviewDTO>>(entities).Returns(expected);

            Assert.Same(expected, await meetingReviewService.GetAllMeetings());
        }

        [Fact]
        public async Task GetMeetingReviewById_ReturnsMappedDto()
        {
            var entity = new MeetingReview { Id = 3 };
            var expected = new MeetingReviewDTO { Id = 3 };
            reviewRepo.GetMeetingByIdAsync(3).Returns(entity);
            mapper.Map<MeetingReviewDTO>(entity).Returns(expected);

            Assert.Same(expected, await meetingReviewService.GetMeetingReviewById(3));
        }
    }
}
