using UserManagement.Models;

namespace UserManagement.Interfaces
{
    public interface IDeletedUser
    {
        List<DeletedUser> GetAllDeletedUsers();
        DeletedUser AddDeletedUser(DeletedUser user);
        DeletedUser GetDeletedUser(int id); // admin için // for admin
        DeletedUser GetDeletedUser(string username);        
        string GetDeletedUserEmail(int id);
        
    }
}
