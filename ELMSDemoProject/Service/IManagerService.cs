using ELMSDemoProject.Models;

namespace ELMSDemoProject.Service
{
    public interface IManagerService
    {
        List<Users> GetDepartmentEmployees(int managerId);
        Users GetEmployee(int id);
        void UpdateEmployee(Users user);
        void DeleteEmployee(int id);

        List<LeaveRequest> GetEmployeeLeaves(int managerId);
        void ApproveLeave(int id);
        void RejectLeave(int id);

        List<LeaveRequest> GetMyLeaves(int managerId);
        int ApplyLeave(LeaveRequest leave);
        int UpdateMyLeave(LeaveRequest leave);
        int DeleteMyLeave(int id);
        LeaveRequest GetLeaveById(int id);
    }
}
