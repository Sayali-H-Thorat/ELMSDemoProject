using ELMSDemoProject.Data;
using ELMSDemoProject.Models;
using Microsoft.EntityFrameworkCore;

namespace ELMSDemoProject.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext db;
        public EmployeeRepository(ApplicationDbContext db)
        {
            this.db = db;
            
        }
        int IEmployeeRepository.ApplyLeave(LeaveRequest leavetype)
        {
            int result=0;
            db.LeaveRequest.Add(leavetype);
            result = db.SaveChanges();
            return result;
        }

        int IEmployeeRepository.DeleteLeave(int id)
        {
            var leave = db.LeaveRequest.Find(id);
            if (leave != null && leave.Status?.ToLower() == "pending")
            {
                db.LeaveRequest.Remove(leave);
                return db.SaveChanges();
            }
            else
            {
                return 0;
            }
        }

        IEnumerable<LeaveRequest> IEmployeeRepository.GetMyLeaves(int id)
        {
            return db.LeaveRequest.Include(l=>l.LeaveType).Where(x => x.UserId == id).ToList();
        }

        LeaveRequest IEmployeeRepository.GetLeaveById(int id)
        {
            return db.LeaveRequest.Include(l => l.LeaveType).FirstOrDefault(l=>l.RequestId==id);
        }

        int IEmployeeRepository.UpdateLeave(LeaveRequest leaverequest)
        {
            var model = db.LeaveRequest.Find(leaverequest.RequestId);
            if (model != null && model.Status.ToLower() == "pending")
            {
                // Update only the fields you allow the employee to edit

                model.LeaveId = leaverequest.LeaveId;
                model.FromDate = leaverequest.FromDate;
                model.ToDate = leaverequest.ToDate;
                model.Reason = leaverequest.Reason;
                //model.Status = leaverequest.Status; // If status should be editable
                                                            // Add more fields as needed

                return db.SaveChanges();
            }
            return 0;
        }
    }
}
