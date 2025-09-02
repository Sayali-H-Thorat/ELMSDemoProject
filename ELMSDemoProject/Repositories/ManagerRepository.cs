using ELMSDemoProject.Data;
using ELMSDemoProject.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace ELMSDemoProject.Repositories
{
    public class ManagerRepository : IManagerRepository
    {
        private readonly ApplicationDbContext db;
        public ManagerRepository(ApplicationDbContext db)
        {
            this.db = db;
            
        }
        int IManagerRepository.ApplyMyLeave(LeaveRequest leave)
        {
            int result = 0;
            db.LeaveRequest.Add(leave);
            result = db.SaveChanges();
            return result; ;
        }

        void IManagerRepository.ApproveLeave(int id)
        {
            var leave = db.LeaveRequest.FirstOrDefault(l => l.RequestId == id);
            if (leave != null)
            {
                leave.Status = "Approved";
                db.SaveChanges();
            }
        }

        void IManagerRepository.DeleteEmployee(int id)
        {
            var user = db.Users.Find(id);
            if (user != null)
            {
                user.IsActive = 0; // Soft delete
                db.SaveChanges();
            }
        }

        int IManagerRepository.DeleteMyLeave(int id)
        {
            var leave = db.LeaveRequest.Find(id);
            if (leave != null)
            {
                db.LeaveRequest.Remove(leave);
                return db.SaveChanges();
            }
            else
            {
                return 0;
            }
        }

        Users IManagerRepository.GetEmployeeById(int id)
        {
           var result= db.Users
             .Include(u => u.Department)
             .FirstOrDefault(u => u.UserId == id);
            return result;
        }

        List<Users> IManagerRepository.GetEmployeesByDepartment(int managerId)
        {
            var manager = db.Users.FirstOrDefault(u => u.UserId == managerId && u.IsActive == 1);

            if (manager == null)
                return new List<Users>();

            var result = db.Users.Include(u => u.Department)
                .Where(u => u.DepartmentId == manager.DepartmentId &&
                            u.RoleId == 3 &&
                            u.IsActive == 1)
                .ToList();

            return result;
        }

        LeaveRequest IManagerRepository.GetLeaveById(int id)
        {
            var result= db.LeaveRequest
             .Include(l => l.LeaveType)
             .FirstOrDefault(l => l.RequestId == id && l.Status.ToLower() == "pending");
            return result;
        }

        List<LeaveRequest> IManagerRepository.GetLeavesOfEmployees(int managerId)
        {
            var manager = db.Users.FirstOrDefault(u => u.UserId == managerId && u.IsActive == 1);
            if (manager == null)
                return new List<LeaveRequest>();

            var employeeIds = db.Users
                .Where(u => u.DepartmentId == manager.DepartmentId &&
                            u.RoleId == 3 &&
                            u.IsActive == 1)
                .Select(u => u.UserId)
                .ToList();

            var result = db.LeaveRequest
                 .Include(l => l.Users)
                .Include(l => l.LeaveType)
                .Where(lr => employeeIds.Contains(lr.UserId))
                .ToList();

            return result;
        }

        List<LeaveRequest> IManagerRepository.GetMyLeaves(int managerId)
        {
            var result= db.LeaveRequest
             .Where(l => l.UserId == managerId)
             .Include(l => l.LeaveType) 
             .ToList();
            return result;
        }

        void IManagerRepository.RejectLeave(int id)
        {
            var leave = db.LeaveRequest.FirstOrDefault(l => l.RequestId == id);
            if (leave != null)
            {
                leave.Status = "Rejected";
                db.SaveChanges();
            }

        }

        void IManagerRepository.UpdateEmployee(Users user)
        {
            var existingUser = db.Users.FirstOrDefault(u => u.UserId == user.UserId);

            if (existingUser != null)
            {
                // Only update safe/modifiable fields
                existingUser.UserName = user.UserName;
                existingUser.Email = user.Email;
                existingUser.Password = user.Password;
                existingUser.Contact = user.Contact;
                existingUser.DepartmentId = user.DepartmentId;

                db.SaveChanges();
            }
        }

        int IManagerRepository.UpdateMyLeave(LeaveRequest leaverequest)
        {
            var model = db.LeaveRequest.Find(leaverequest.RequestId);
            if (model != null && model.Status.ToLower() == "pending")
            {
                model.LeaveId = leaverequest.LeaveId;
                model.FromDate = leaverequest.FromDate;
                model.ToDate = leaverequest.ToDate;
                model.Reason = leaverequest.Reason;

                return db.SaveChanges();
            }
            return 0;
        }

    }
}
