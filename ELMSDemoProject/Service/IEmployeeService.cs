using ELMSDemoProject.Models;

namespace ELMSDemoProject.Service
{
    public interface IEmployeeService
    {
        IEnumerable<LeaveRequest> GetMyLeaves(int id);
        LeaveRequest GetLeaveById(int id);
        int ApplyLeave(LeaveRequest leaverequest);
        int UpdateLeave(LeaveRequest leaverequest);
        int DeleteLeave(int id);
    }
}
