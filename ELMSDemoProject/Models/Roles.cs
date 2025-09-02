using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ELMSDemoProject.Models
{
    [Table("Roles")]
    public class Roles
    {
        [Key]
        public int RoleId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string? RoleName { get; set; }

        public ICollection<Users>? Users { get; set; }
    }
}
