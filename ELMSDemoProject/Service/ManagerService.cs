using ELMSDemoProject.Models;
using ELMSDemoProject.Repositories;

namespace ELMSDemoProject.Service
{
    public class ManagerService : IManagerService
    {
        private readonly IManagerRepository repo;
        public ManagerService(IManagerRepository repo)
        {
            this.repo = repo;
            
        }
        int IManagerService.ApplyLeave(LeaveRequest leave)
        {
            return repo.ApplyMyLeave(leave);
        }

        void IManagerService.ApproveLeave(int id)
        {
            repo.ApproveLeave(id);
        }

        void IManagerService.DeleteEmployee(int id)
        {
            repo.DeleteEmployee(id);
        }

        int IManagerService.DeleteMyLeave(int id)
        {
            return repo.DeleteMyLeave(id);
        }

        List<Users> IManagerService.GetDepartmentEmployees(int managerId)
        {
            return repo.GetEmployeesByDepartment(managerId);
        }

        Users IManagerService.GetEmployee(int id)
        {
            return repo.GetEmployeeById(id);
        }

        List<LeaveRequest> IManagerService.GetEmployeeLeaves(int managerId)
        {
            return repo.GetLeavesOfEmployees(managerId);
        }

        List<LeaveRequest> IManagerService.GetMyLeaves(int managerId)
        {
           return repo.GetMyLeaves(managerId);
        }

        void IManagerService.RejectLeave(int id)
        {
            repo.RejectLeave(id);
        }

        void IManagerService.UpdateEmployee(Users user)
        {
            repo.UpdateEmployee(user);
        }

        int IManagerService.UpdateMyLeave(LeaveRequest leave)
        {
            return repo.UpdateMyLeave(leave);
        }
        LeaveRequest IManagerService.GetLeaveById(int id)
        {
            return repo.GetLeaveById(id);
        }
    }
}
