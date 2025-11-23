using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using UserManagement.DataAccess;
using UserManagement.Interfaces;
using UserManagement.Models;

namespace UserManagement.InterfaceImpelements
{
    public class UserImplement : IUser
    {

        string IUser.ChangePassword(string username, string password, string newpassword)
        {
            throw new NotImplementedException();
        }

        private void sendEmail(User user)
        {
           
        }
        public string ResetPassword(string usernameOrEmail)
        {
            if(string.IsNullOrEmpty(usernameOrEmail)) { throw new ArgumentNullException("Bu alan boş olamaz"); }
            else 
                using(var AppDbContext = new AppDbContext())
                {
                    try
                    {
                        var user = AppDbContext.Users.FirstOrDefault(u => u.UserName == usernameOrEmail || u.Email == usernameOrEmail);
                        if (user != null)
                        {
                            sendEmail(user,islem);
                        }
                    }

                    catch 
                    {
                        return "Bu e mail veya kullanıcı adına sahip hesap bulunamadı";
                    }

                    
                }
        }

        public User ChangePassword(string username, string password, string newpassword)
        {
            throw new NotImplementedException();
        }

        public void DeleteUser(string username, string password)
        {
            using (var AppDbContext = new AppDbContext())
            {
                User deletedUser = AppDbContext.Users.FirstOrDefault(u => u.UserName == username && BCrypt.Net.BCrypt.Verify(password, u.Password));
                DeletedUser user = new DeletedUser();
                if (deletedUser != null)
                {
                    user.Id = deletedUser.Id; user.UserName = deletedUser.UserName;
                    user.Email = deletedUser.Email; user.Password = password;
                    user.Name = deletedUser.Name; user.LastName = deletedUser.LastName;
                    AppDbContext.Users.Remove(deletedUser);
                    AppDbContext.SaveChanges();
                }

                else { throw new NotImplementedException(); }
            }
        }

        public List<User> GetAllUsers()
        {
            using (var AppDbContext = new AppDbContext())
            {
                return AppDbContext.Users.ToList();
            }
        }

        public User GetUser(int id)
        {
            using (var AppDbContext = new AppDbContext())
            {
                return AppDbContext.Users.Find(id);
            }
        }

        public User GetUser(string username)
        {
            using (var AppDbContext = new AppDbContext())
            {
                var user = AppDbContext.Users.FirstOrDefault(u => u.UserName == username);
                return user;
            }
        }

        public bool Login(string username, string password)
        {          
                using (var AppDbContext = new AppDbContext())
                {
                    // 1. Önce kullanıcıyı bul
                    var user = AppDbContext.Users.FirstOrDefault(u => u.UserName == username);

                    // 2. Kullanıcı yoksa false dön
                    if (user == null)
                        return false;

                    // 3. Şifreyi kontrol et (memory'de)
                    return BCrypt.Net.BCrypt.Verify(password, user.Password);
                }
            
        }

        public User Register(User user)
        {
            using (var AppDbContext = new AppDbContext())
            {

                if (AppDbContext.Users.Any(u => u.UserName == user.UserName))
                {
                    throw new Exception("Kullanıcı adı zaten mevcut");
                }
                if (string.IsNullOrWhiteSpace(user.Password) || user.Password.Length < 6)
                {
                    throw new Exception("Şifre en az 6 karakter olmalı");
                }
                user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password); // Şifrelerin hashlenerek saklanması güvenlik için önemliymiş 
                AppDbContext.Users.Add(user);
                AppDbContext.SaveChanges();

                return user; // Eklenen kullanıcıyı döndür
            }
        }

       
    }
}
