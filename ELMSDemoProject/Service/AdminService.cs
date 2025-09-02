using ELMSDemoProject.Models;
using ELMSDemoProject.Repositories;

namespace ELMSDemoProject.Service
{
    public class AdminService : IAdminService
    {
        private readonly IAdminRepository repo;
        public AdminService(IAdminRepository repo)
        {
            this.repo = repo;
            
        }
        void IAdminService.AddDepartment(Departments department)
        {
            repo.AddDepartment(department);
        }

        void IAdminService.AddLeaveType(LeaveType leaveType)
        {
            repo.AddLeaveType(leaveType);
        }

        void IAdminService.AssignManagerRole(int userId)
        {
            repo.AssignManagerRole(userId);
        }

        void IAdminService.DeleteDepartment(int id)
        {
            repo.DeleteDepartment(id);
        }

        void IAdminService.DeleteEmployee(int id)
        {
            repo.DeleteEmployee(id);
        }

        void IAdminService.DeleteLeaveType(int id)
        {
            repo.DeleteLeaveType(id);
        }

        Departments IAdminService.GetDepartmentById(int id)
        {
            return repo.GetDepartmentById(id);
        }

        List<Departments> IAdminService.GetDepartments()
        {
            return repo.GetDepartments();
        }

        Users IAdminService.GetEmployeeById(int id)
        {
            return repo.GetEmployeeById(id);
        }

        List<Users> IAdminService.GetEmployees()
        {
            return repo.GetEmployees();
        }

        LeaveType IAdminService.GetLeaveTypeById(int id)
        {
            return repo.GetLeaveTypeById(id);
        }

        List<LeaveType> IAdminService.GetLeaveTypes()
        {
            return repo.GetLeaveTypes();
        }

        void IAdminService.UpdateDepartment(Departments department)
        {
            repo.UpdateDepartment(department);
        }

        void IAdminService.UpdateEmployee(Users user)
        {
            repo.UpdateEmployee(user);
        }

        void IAdminService.UpdateLeaveType(LeaveType leaveType)
        {
            repo.UpdateLeaveType(leaveType);
        }
        public List<LeaveRequest> GetManagerLeaves()
        {
            return repo.GetManagerLeaves();
        }

        public void ApproveManagerLeave(int leaveId)
        {
            repo.ApproveManagerLeave(leaveId);
        }

        public void RejectManagerLeave(int leaveId)
        {
            repo.RejectManagerLeave(leaveId);
        }

    }
}
