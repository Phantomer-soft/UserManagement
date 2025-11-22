using System.ComponentModel.DataAnnotations;

namespace UserManagement.Models
{
    public class DeletedUser
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }

        public static implicit operator DeletedUser?(User? v)
        {
            throw new NotImplementedException();
        }
    }
}
