using AutoMapper;
using prog_ing_azrv.Server.DTOs.UserUser;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Models.M2N;

namespace prog_ing_azrv.Server.Implementations.Services
{
    public class UserUserService:IUserUserService
    {
        private readonly IUnitOfWork uow;
        private readonly IMapper mapper;
        public UserUserService(IUnitOfWork uow, IMapper mapper)
        {
            this.uow = uow;
            this.mapper= mapper;
        }

        public async Task<ICollection<UserUserDTO>> GetAllUserUserByUserIds(string userId)
        {
            var userUser = await uow.UserUser.GetUserUserByUserIdsAsync(userId);
            return mapper.Map<ICollection<UserUserDTO>>(userUser);
        }
    }
}
