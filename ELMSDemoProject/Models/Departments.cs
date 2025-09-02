using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ELMSDemoProject.Models
{
    [Table("Departments")]
    public class Departments
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required(ErrorMessage = "Department name is required")]
        public string? DepartmentName { get; set; }

        public ICollection<Users>? Users { get; set; }
    }
}
