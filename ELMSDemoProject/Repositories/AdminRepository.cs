using ELMSDemoProject.Data;
using ELMSDemoProject.Models;
using Microsoft.EntityFrameworkCore;

namespace ELMSDemoProject.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly ApplicationDbContext db;
        public AdminRepository(ApplicationDbContext db)
        {
            this.db = db;

        }
        void IAdminRepository.AddDepartment(Departments department)
        {
            db.Departments.Add(department);
            db.SaveChanges();
        }

        void IAdminRepository.AddLeaveType(LeaveType leaveType)
        {
            db.LeaveType.Add(leaveType);
            db.SaveChanges();
        }

        void IAdminRepository.AssignManagerRole(int userId)
        {
            var user = db.Users.Find(userId);
            if(user!=null && user.RoleId==3)
            {
                user.RoleId = 2;
                db.SaveChanges();
            }
        }

        void IAdminRepository.DeleteDepartment(int id)
        {
            var dept = db.Departments.Find(id);
            if(dept!=null)
            {
                db.Departments.Remove(dept);
                db.SaveChanges();
            }
        }

        void IAdminRepository.DeleteEmployee(int id)
        {
            var user = db.Users.Find(id);
            if (user != null)
            {
                user.IsActive = 0; // Soft delete
                db.SaveChanges();
            }
        }

        void IAdminRepository.DeleteLeaveType(int id)
        {
            var leave = db.LeaveType.Find(id);
            if(leave!=null)
            {
                db.LeaveType.Remove(leave);
                db.SaveChanges();
            }
        }

        Departments IAdminRepository.GetDepartmentById(int id)
        {
            return db.Departments.Find(id);
        }

        List<Departments> IAdminRepository.GetDepartments()
        {
            return db.Departments.ToList();
        }

        Users IAdminRepository.GetEmployeeById(int id)
        {
            return db.Users.Find(id);
        }

        List<Users> IAdminRepository.GetEmployees()
        {
            return db.Users
          .Include(u => u.Department)
          .Where(u => u.IsActive == 1 && (u.RoleId == 2 || u.RoleId == 3))
          .ToList();
        }

        LeaveType IAdminRepository.GetLeaveTypeById(int id)
        {
            return db.LeaveType.Find(id);
        }

        List<LeaveType> IAdminRepository.GetLeaveTypes()
        {
            return db.LeaveType.ToList();
        }

        void IAdminRepository.UpdateDepartment(Departments department)
        {
          var dept=  db.Departments.FirstOrDefault(d=>d.DepartmentId==department.DepartmentId);
            if(dept!=null)
            {
                dept.DepartmentName = department.DepartmentName;
                db.SaveChanges();
            }
           
        }

        void IAdminRepository.UpdateEmployee(Users user)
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

        void IAdminRepository.UpdateLeaveType(LeaveType leaveType)
        {
            var leave = db.LeaveType.FirstOrDefault(l => l.LeaveId == leaveType.LeaveId);
            if (leave != null)
            {
                leave.LeaveName = leaveType.LeaveName;                
                db.SaveChanges();
            }
        }
        public List<LeaveRequest> GetManagerLeaves()
        {
            return db.LeaveRequest
                     .Include(l => l.Users)
                     .Include(l => l.LeaveType)
                     .Where(l => l.Users.RoleId == 2) // 2 => Manager
                     .ToList();
        }

        public void ApproveManagerLeave(int leaveId)
        {
            var leave = db.LeaveRequest.FirstOrDefault(l => l.RequestId == leaveId);
            if (leave != null)
            {
                leave.Status = "Approved";
                db.SaveChanges();
            }
        }

        public void RejectManagerLeave(int leaveId)
        {
            var leave = db.LeaveRequest.FirstOrDefault(l => l.RequestId == leaveId);
            if (leave != null)
            {
                leave.Status = "Rejected";
                db.SaveChanges();
            }
        }

    }
}
