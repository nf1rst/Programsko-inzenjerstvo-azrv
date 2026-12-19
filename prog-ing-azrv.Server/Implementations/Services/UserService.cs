using prog_ing_azrv.Server.DTOs.User;
using prog_ing_azrv.Server.Exceptions;
using prog_ing_azrv.Server.Interfaces.Repos;
using prog_ing_azrv.Server.Interfaces.Services;
using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.Implementations.Services
{
    public class UserService : IUserSErvice
    {
        private readonly IUnitOfWork uow;
        public UserService(IUnitOfWork uow)
        {
            this.uow = uow;
        }
        public async Task DeleteUser(string username)
        {
            var user = await uow.Users.GetUserByUsernameAsync(username);
            await uow.Users.DeleteUserAsync(user);
            await uow.SaveChangesAsync();
        }

        public async Task<UserDTO> GetUserByUsername(string username)
        {
            var user = await uow.Users.GetUserByUsernameAsync(username);
            if (user is null) throw new NoSuchInstanceException($"No user with username{username}");
            UserDTO dto = new UserDTO() { Username = user.UserName, Bio = user.Bio };
            return dto;
        }

        public async Task InserUser(string username, string password, string bio)
        {
            var user  = new User() {  UserName = username, Bio = bio };
            await uow.Users.InsertUserAsync(user);
        }

        public async Task UpdateUser(string userID,string newBio)
        {
            User user = await uow.Users.GetUserByUserIdAsync(userID);
            if (user is null) throw new NoSuchInstanceException($"No user with the id {userID} found");
            user.Bio= newBio;
            await uow.Users.UpdateUserAsync(user);
        }
    }
}
