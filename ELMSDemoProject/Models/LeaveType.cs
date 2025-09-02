using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ELMSDemoProject.Models
{
    [Table("LeaveType")]
    public class LeaveType
    {
        [Key]
        public int LeaveId { get; set; }

        [Required(ErrorMessage = "Please enter leave type like casual,sick,paid,unpaid etc")]
        public string? LeaveName { get; set; }
        public ICollection<LeaveRequest>? LeaveRequests { get; set; }
    }
}
