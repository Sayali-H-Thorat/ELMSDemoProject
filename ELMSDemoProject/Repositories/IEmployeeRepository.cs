using ELMSDemoProject.Models;
using static System.Reflection.Metadata.BlobBuilder;

namespace ELMSDemoProject.Repositories
{
    public interface IEmployeeRepository
    {
        IEnumerable<LeaveRequest> GetMyLeaves(int id);
        LeaveRequest GetLeaveById(int id);
        int ApplyLeave(LeaveRequest leaverequest);
        int UpdateLeave(LeaveRequest leaverequest);
        int DeleteLeave(int id);
    }
}
