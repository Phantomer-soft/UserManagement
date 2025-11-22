//using Microsoft.EntityFrameworkCore;
//using UserManagement.DataAccess;
//using UserManagement.Interfaces;
//using UserManagement.Models;

//namespace UserManagement.InterfaceImpelements
//{
//    public class UserImplement : IUser
//    {
//        public UserImplement() { }

//        User IUser.ChangePassword(string username, string email)
//        {
//            throw new NotImplementedException();
//        }

//        User IUser.ChangePassword(string username, string password, string newpassword)
//        {
//            throw new NotImplementedException();
//        }

//        void IUser.DeleteUser(string username, string password)
//        {
//            using (var AppDbContext = new AppDbContext())
//            {
//                User deletedUser = AppDbContext.Users.FirstOrDefault(u => u.UserName == username && BCrypt.Net.BCrypt.Verify(password, u.Password));
//                DeletedUser user = new DeletedUser();
//                if (deletedUser != null)
//                {
//                    user.Id = deletedUser.Id; user.UserName = deletedUser.UserName;
//                    user.Email = deletedUser.Email; user.Password = password;
//                    user.Name = deletedUser.Name; user.LastName = deletedUser.LastName;
//                    AppDbContext.Users.Remove(deletedUser);
//                    AppDbContext.SaveChanges();
//                }

//                else { throw new NotImplementedException(); }


//            }

//        }

//        List<User> IUser.GetAllUsers()
//        {
//            using (var AppDbContext = new AppDbContext())
//            {
//                return AppDbContext.Users.ToList();
//            }
//        }

//        User IUser.GetUser(int id)
//        {
//using (var AppDbContext = new AppDbContext())
//{
//    return AppDbContext.Users.Find(id);
//}

//        }

//        User IUser.GetUser(string username)
//        {
//using (var AppDbContext = new AppDbContext())
//{
//    var user = AppDbContext.Users.FirstOrDefault(u => u.UserName == username);
//    return user;
//}
//        }

//        bool IUser.Login(string username, string password)
//        {
//            using (var AppDbContext = new AppDbContext())
//            {

//                var logUser = AppDbContext.Users.FirstOrDefault(u => u.UserName == username && BCrypt.Net.BCrypt.Verify(password, u.Password));
//                // BCRYPT DE BOOL DEĞER VERECEĞİ İÇİN İKİSİ DE TRUE OLURSA GİRİŞ SAĞLANACAK
//                if (logUser != null) return true;
//                return false;
//            }
//        }

//        User IUser.Register(User user)
//        {
//            using (var AppDbContext = new AppDbContext())
//            {

//                if (AppDbContext.Users.Any(u => u.UserName == user.UserName))
//                {
//                    throw new Exception("Kullanıcı adı zaten mevcut");
//                }
//                if (string.IsNullOrWhiteSpace(user.Password) || user.Password.Length < 6)
//                {
//                    throw new Exception("Şifre en az 6 karakter olmalı");
//                }
//                user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password); // Şifrelerin hashlenerek saklanması güvenlik için önemliymiş 

//                AppDbContext.Users.Add(user);
//                AppDbContext.SaveChanges();

//                return user; // Eklenen kullanıcıyı döndür
//            }
//        }
//    }
//}
