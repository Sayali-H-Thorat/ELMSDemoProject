using ELMSDemoProject.Models;
using ELMSDemoProject.Repositories;

namespace ELMSDemoProject.Service
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository repo;
        public EmployeeService(IEmployeeRepository repo)
        {
            this.repo = repo;
            
        }
        int IEmployeeService.ApplyLeave(LeaveRequest leaverequest)
        {
            return repo.ApplyLeave(leaverequest);
        }

        int IEmployeeService.DeleteLeave(int id)
        {
            return repo.DeleteLeave(id);
        }

        IEnumerable<LeaveRequest> IEmployeeService.GetMyLeaves(int id)
        {
            return repo.GetMyLeaves(id);
        }

        LeaveRequest IEmployeeService.GetLeaveById(int id)
        {
            return repo.GetLeaveById(id);
        }

        int IEmployeeService.UpdateLeave(LeaveRequest leaverequest)
        {
            return repo.UpdateLeave(leaverequest);
        }
    }
}
