namespace prog_ing_azrv.Server.Interfaces.Repos
{
    public interface IUnitOfWork:IDisposable
    {
        public IUserRepo Users{ get; }
        public ISkillRepo Skills { get; }
        public IUserSkillRepo UserSkills { get; }
        public IUserUserRepo UserUser{ get;}
        public IAdvertisementRepo Advertisements{ get; }
        public ISkillCategoryRepo SkillCategories{ get; }
        public ILocationRepo Locations{ get; }
        public IMeetingRepo Meetings{ get; }
        public IMeetingRequestRepo MeetingRequests{ get; }
        public IMeetingReviewRepo MeetingReviews{ get; set; }
        Task<int> SaveChangesAsync();
    }
}
