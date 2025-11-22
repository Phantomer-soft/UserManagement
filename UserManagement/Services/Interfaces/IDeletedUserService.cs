using UserManagement.Models;

namespace UserManagement.Services.Interfaces
{
    public interface IDeletedUserService
    {
        List<DeletedUser> GetAllDeletedUsers();
        DeletedUser AddDeletedUser(DeletedUser user);
        DeletedUser GetDeletedUser(int id); 
        DeletedUser GetDeletedUser(string username);
        string GetDeletedUserEmail(int id);
    }
}
