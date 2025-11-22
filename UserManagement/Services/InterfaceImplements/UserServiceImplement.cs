using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using UserManagement.InterfaceImpelements;
using UserManagement.Interfaces;
using UserManagement.Models;
using UserManagement.Services.Interfaces;

public class UserServiceImplement : IUserService
{
    private readonly IUser _userImplement;

    public UserServiceImplement()
    {
    }

    // Dependency Injection
    public UserServiceImplement(IUser userImplement)
    {
        _userImplement = userImplement;
    }

    public User ChangePassword(string username, string email)
    {
        return _userImplement.ChangePassword(username, email);
    }

    public User ChangePassword(string username, string password, string newpassword)
    {
        return _userImplement.ChangePassword(username, password, newpassword);
    }

    public void DeleteUser(string username, string password)
    {
        _userImplement.DeleteUser(username, password);
    }

    public User GetUser(int id)
    {
        return _userImplement.GetUser(id);
    }

    public User GetUser(string username)
    {
        return _userImplement.GetUser(username);
    }

    public List<User> GetUsers()
    {
        return _userImplement.GetAllUsers();
    }

    public bool Login(string username, string password)
    {
       return _userImplement.Login(username, password);
    }

    public User Register(User user)
    {
        return _userImplement.Register(user);
    }
}