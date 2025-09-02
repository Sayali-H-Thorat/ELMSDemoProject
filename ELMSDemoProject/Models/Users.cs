using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;

namespace ELMSDemoProject.Models
{
    [Table("Users")]
    public class Users
    {
        [Key]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [MaxLength(55, ErrorMessage = "Maximum length is 55 characters")]
        [MinLength(3, ErrorMessage = "Minimum length is 3 characters")]
        public string? UserName { get; set; }


        [Required(ErrorMessage = "Email Id is required")]
        public string? Email { get; set; }


        [Required(ErrorMessage = "Password is required")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Contact no is required")]
        public string? Contact { get; set; }

        public int IsActive { get; set; } = 1;

        [ForeignKey("Roles")]
        public int RoleId { get; set; } = 3;

        [ValidateNever]
        public Roles? Roles { get; set; }

        [ValidateNever]
        public ICollection<LeaveRequest>? LeaveRequest { get; set; }

        public int DepartmentId { get; set; }

        [ForeignKey("DepartmentId")]
        public Departments? Department { get; set; }

    }
}
