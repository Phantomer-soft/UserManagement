using UserManagement.DataAccess;
using UserManagement.Interfaces;
using UserManagement.Models;

namespace UserManagement.InterfaceImpelements
{
    public class DeletedUserImplement : IDeletedUser
    {
        public DeletedUser AddDeletedUser(DeletedUser user)
        {
            using (var AppDbContext = new AppDbContext())
            {
                AppDbContext.DeletedUsers.Add(user);
                return user;
            }
            
        }
        public List<DeletedUser> GetAllDeletedUsers()
        {
            throw new NotImplementedException();
        }

        public DeletedUser GetDeletedUser(int id)
        {
            throw new NotImplementedException();
        }

        public DeletedUser GetDeletedUser(string username)
        {
            throw new NotImplementedException();
        }

        string IDeletedUser.GetDeletedUserEmail(int id)
        {
            throw new NotImplementedException();
        }
    }
}
