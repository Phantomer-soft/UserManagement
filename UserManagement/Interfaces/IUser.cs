using UserManagement.Models;
namespace UserManagement.Interfaces
{
    public interface IUser
    {
        List<User> GetAllUsers();
        User GetUser(int id);// admin için // for admin
        User GetUser(string username);
        User Register(User user);
        User ChangePassword(string username,string email);
        User ChangePassword(string username, string password,string newpassword);
        bool Login(string username,string password);
        void DeleteUser(string username, string password);

    }
}
