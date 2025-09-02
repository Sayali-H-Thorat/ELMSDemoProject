using ELMSDemoProject.Models;

namespace ELMSDemoProject.Repositories
{
    public interface IAdminRepository
    {
        // Department
        List<Departments> GetDepartments();
        Departments GetDepartmentById(int id);
        void AddDepartment(Departments department);
        void UpdateDepartment(Departments department);
        void DeleteDepartment(int id);

        // Leave Types
        List<LeaveType> GetLeaveTypes();
        LeaveType GetLeaveTypeById(int id);
        void AddLeaveType(LeaveType leaveType);
        void UpdateLeaveType(LeaveType leaveType);
        void DeleteLeaveType(int id);

        // Employees
        List<Users> GetEmployees();
        Users GetEmployeeById(int id);
        void UpdateEmployee(Users user);
        void DeleteEmployee(int id);

        // Role Assigning
        void AssignManagerRole(int userId);
        List<LeaveRequest> GetManagerLeaves();
        void ApproveManagerLeave(int leaveId);
        void RejectManagerLeave(int leaveId);

    }

    
}
