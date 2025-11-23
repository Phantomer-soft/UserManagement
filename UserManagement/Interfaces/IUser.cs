using UserManagement.Models;
namespace UserManagement.Interfaces
{
    public interface IUser
    {
        public List<User> GetAllUsers();
        public User GetUser(int id);// admin için // for admin
        public User GetUser(string username);
        public User Register(User user);
        public string ResetPassword(string usernameOrEmail);
        public string ChangePassword(string username, string password,string newpassword);
        public bool Login(string username,string password);
        public void DeleteUser(string username, string password);
    }
}
