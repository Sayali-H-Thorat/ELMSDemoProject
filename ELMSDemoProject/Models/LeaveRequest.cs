using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ELMSDemoProject.Models
{
    [Table("LeaveRequest")]
    public class LeaveRequest
    {
        [Key]
        public int RequestId { get; set; }
        public int UserId { get; set; }

        [ForeignKey("LeaveType")]
        public int LeaveId { get; set; }

        [Required(ErrorMessage = "From date is required")]
        public DateTime FromDate { get; set; }

        [Required(ErrorMessage = "To Date is required")]
        public DateTime ToDate { get; set; }

        public string? Status { get; set; } = "Pending";

        [Required(ErrorMessage = "Reason for leave is required")]
        public string? Reason { get; set; }

        [ForeignKey("UserId")]
        public Users? Users { get; set; }
        public LeaveType? LeaveType { get; set; }
    }
}
