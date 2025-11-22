using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Models;
using UserManagement.Services.Interfaces;


namespace UserManagement.Controllers
{

    [Route("api/[controller]")] // BAŞTA APİ DAHA SONRA CONTROLLER ADI
    [ApiController]

    public class UsersController : ControllerBase
    {

        private IUserService _userService;


        public UsersController()
        {
            _userService = new UserServiceImplement();
        }

        [HttpGet("getusers")]
        public List<User> GetUsers() 
        { 
         return _userService.GetUsers();   
        }

        [HttpGet("getbyid")]
        public User GetUser(int id)
        {
            return _userService.GetUser(id);
        }

        [HttpGet("getbyusername")]
        public User GetUser(string username)
        {
            return _userService.GetUser(username);
        }

        [HttpPost("register")]
        public void Register(User user) 
        {           
            _userService.Register(user);
        }

        [HttpPut("login")]
        public bool Login(string username, string password)
        {
            return _userService.Login(username, password);
        }
    }
}
