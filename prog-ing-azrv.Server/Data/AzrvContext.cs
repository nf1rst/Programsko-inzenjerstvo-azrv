using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using prog_ing_azrv.Server.Models;
using prog_ing_azrv.Server.Models.Enums;
using prog_ing_azrv.Server.Models.M2N;

namespace prog_ing_azrv.Server.Data
{
    public class AzrvContext:IdentityDbContext<User>
    {

        public AzrvContext(DbContextOptions<AzrvContext>options):base(options){}

        public DbSet<Skill> Skills{ get; set; }
        public DbSet<User> Users{ get; set; }
        public DbSet<UserSkill> UserSkills { get; set; }
        public DbSet<UserUser> UserUser{ get; set; }
        public DbSet<Advertisement>Advertisement{ get; set; }
        public DbSet<SkillCategory> SkillCategory{ get; set; }
        public DbSet<Location> Location{ get; set; }
        public DbSet<MeetingRequest> MeetingRequests{ get; set; }
        public DbSet<Meeting> Meetings{ get; set; }
        public DbSet<MeetingReview>MeetingReviews{ get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            //////////////////////// DB CONFIGURATION ////////////////////////
            builder.Entity<Skill>()
                .HasOne(s => s.SkillCategory)
                .WithMany(sc => sc.Skills)
                .HasForeignKey(s => s.SkillCategoryID);

            builder.Entity<UserUser>()
                .HasOne(uu => uu.FirstUser)
                .WithMany(u => u.FriendshipsFirst)
                .HasForeignKey(uu => uu.FirstUserID);

            builder.Entity<UserUser>()
                .HasOne(uu => uu.SecondUser)
                .WithMany(u => u.FriendshipsSecond)
                .HasForeignKey(uu => uu.SecondUserID);

            builder.Entity<UserSkill>()
                .HasOne(us => us.Skill)
                .WithMany(s => s.UserSkills)
                .HasForeignKey(us => us.SkillID);

            builder.Entity<UserSkill>()
                .HasOne(us => us.User)
                .WithMany(u => u.UserSkills)
                .HasForeignKey(us => us.UserID);

            builder.Entity<UserSkill>()
                .HasOne(us => us.SkillLevel)
                .WithMany(sl => sl.UserSkills)
                .HasForeignKey(us => us.SkillLevelID);

            builder.Entity<UserSkill>()
                .HasOne(us => us.WantedStatus)
                .WithMany(ws => ws.UserSkill)
                .HasForeignKey(us => us.WantedStatusId);

            builder.Entity<UserUser>()
                .HasOne(uu => uu.FriendshipStatus)
                .WithMany(fs => fs.UserUser)
                .HasForeignKey(uu => uu.FriendhipStatusID);

            builder.Entity<Advertisement>()
                .HasOne(a => a.UserSkill)
                .WithMany(us => us.Advertisments)
                .HasForeignKey(a => a.UserSkillId);

            builder.Entity<Advertisement>()
                .HasOne(a => a.Location)
                .WithMany(l => l.Advertisements)
                .HasForeignKey(l => l.LocationId);

            builder.Entity<MeetingRequest>()
                .HasOne(mr => mr.Advertisement)
                .WithMany(a => a.Requests)
                .HasForeignKey(mr => mr.AdvertisementID);

            builder.Entity<MeetingRequest>()
                .HasOne(mr => mr.Requester)
                .WithMany(r => r.MeetingRequests)
                .HasForeignKey(mr => mr.RequesterID);

            builder.Entity<Meeting>()
                .HasOne(m => m.MeetingRequest)
                .WithOne()
                .HasForeignKey<Meeting>(m=>m.MeetingRequestId);

            builder.Entity<MeetingReview>()
                .HasOne(mr => mr.Meeting)
                .WithMany(m => m.MeetingReviews)
                .HasForeignKey(m => m.MeetingId);

            builder.Entity<MeetingReview>()
                .HasOne(r => r.Reviewer).WithMany()
                .HasForeignKey(r => r.ReviewerID).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<MeetingReview>()
                .HasOne(r => r.ReviewedUser).WithMany()
                .HasForeignKey(r => r.ReviewedUserID).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<MeetingReview>()
                .HasIndex(r => new { r.MeetingId, r.ReviewerID }).IsUnique();

            //////////////////////// ENUM INSERTION ////////////////////////
            builder.Entity<FriendshipStatus>()
                .HasData(
                    new FriendshipStatus() { Id = 1, Name = "Pending" },
                    new FriendshipStatus() { Id = 2, Name = "Accepted" },
                    new FriendshipStatus() { Id = 3, Name = "Blocked" }
                );

            builder.Entity<WantedStatus>()
                .HasData(
                new WantedStatus() { Id=1, Name="Want"},
                new WantedStatus() { Id=2, Name="Offer"}
                );

            builder.Entity<SkillLevel>()
                .HasData(
                new SkillLevel() { Id=1, Name="Beginner"},
                new SkillLevel() { Id=2, Name="Intermediate"},
                new SkillLevel() { Id=3, Name="Pro"}
                );

            builder.Entity<AdvertisementStatus>()
                .HasData(
                new AdvertisementStatus() { Id = 1, Name = "Active" },
                new AdvertisementStatus() { Id = 2, Name = "Paused" },
                new AdvertisementStatus() { Id = 3, Name = "Inactive" }
                );
        }
    }
}
