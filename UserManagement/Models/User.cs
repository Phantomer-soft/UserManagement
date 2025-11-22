using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace UserManagement.Models
{
    public class User
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required,StringLength(50)]
        public string Name { get; set; }
        [Required, StringLength(50)]
        public string LastName { get; set; }
        [Required, StringLength(20)]
        public string UserName { get; set; }
        [Required, StringLength(32)]
        public string Password { get; set; }
        [Required, StringLength(50),EmailAddress]
        public string Email { get; set; }     


    }
}
