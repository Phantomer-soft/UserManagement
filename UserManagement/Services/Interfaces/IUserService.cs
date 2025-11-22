using UserManagement.Models;
namespace UserManagement.Services.Interfaces

{
    public interface IUserService
    {
        List<User> GetUsers();
        User GetUser(int id);
        User GetUser(string username);
        User Register(User user);
        User ChangePassword(string username, string email);
        User ChangePassword(string username, string password, string newpassword);
        bool Login(string username, string password);
        void DeleteUser(string username, string password);
    }
}
