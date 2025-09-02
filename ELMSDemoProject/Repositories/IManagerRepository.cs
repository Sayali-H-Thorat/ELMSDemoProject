using ELMSDemoProject.Models;

namespace ELMSDemoProject.Repositories
{
    public interface IManagerRepository
    {
        List<Users> GetEmployeesByDepartment(int managerId);
        Users GetEmployeeById(int id);
        void UpdateEmployee(Users user);
        void DeleteEmployee(int id);

        List<LeaveRequest> GetLeavesOfEmployees(int managerId);
        LeaveRequest GetLeaveById(int id);
        void ApproveLeave(int id);
        void RejectLeave(int id);

        List<LeaveRequest> GetMyLeaves(int managerId);
        int ApplyMyLeave(LeaveRequest leave);
        int UpdateMyLeave(LeaveRequest leave);
        int DeleteMyLeave(int id);

    }
}
