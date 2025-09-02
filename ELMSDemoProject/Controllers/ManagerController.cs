using ELMSDemoProject.Data;
using ELMSDemoProject.Models;
using ELMSDemoProject.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ELMSDemoProject.Controllers
{
    public class ManagerController : Controller
    {
        private readonly IManagerService service;
        private readonly ApplicationDbContext db;
        public ManagerController(IManagerService service,ApplicationDbContext db)
        {
            this.service = service;
            this.db = db;
            
        }
        private int GetLoggedInUserId()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return 0;
            }
            else
            {

                return userId.Value;
            }

        }

        // GET: ManagerController
        public ActionResult Index()
        {
            return View();
        }

        public IActionResult DepartmentEmployees()
        {
            try
            {
                int managerId = GetLoggedInUserId();
                var employees = service.GetDepartmentEmployees(managerId);
                return View(employees);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading employees: {ex.Message}";
                return View("ErrorMessage");
            }
        }



        // GET: Manager/EditEmployee/5
        [HttpGet]
        public IActionResult EditEmployee(int id)
        {
            try
            {
                var employee = service.GetEmployee(id);
                if (employee == null)
                {
                    return NotFound();
                }

                // Populate department dropdown
                ViewBag.Departments = db.Departments
                    .Select(d => new SelectListItem
                    {
                        Value = d.DepartmentId.ToString(),
                        Text = d.DepartmentName
                    }).ToList();

                return View(employee); // Will render EditEmployee.cshtml
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading employee: {ex.Message}";
                return RedirectToAction("DepartmentEmployees");
            }
        }

        // POST: Manager/EditEmployee/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditEmployee(Users user)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    service.UpdateEmployee(user);
                    return RedirectToAction("DepartmentEmployees");
                }

                // Reload dropdown if validation fails
                ViewBag.Departments = db.Departments
                    .Select(d => new SelectListItem
                    {
                        Value = d.DepartmentId.ToString(),
                        Text = d.DepartmentName
                    }).ToList();

                return View(user);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error updating employee: {ex.Message}";

                ViewBag.Departments = db.Departments
                    .Select(d => new SelectListItem
                    {
                        Value = d.DepartmentId.ToString(),
                        Text = d.DepartmentName
                    }).ToList();

                return View(user);
            }
        }



        // GET: Manager/Delete/2
        public IActionResult Delete(int id)
        {
            try
            {
                var employee = service.GetEmployee(id); 
                if (employee == null)
                {
                    TempData["ErrorMessage"] = "Employee not found.";
                    return RedirectToAction("DepartmentEmployees");
                }
                return View(employee); 
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error: {ex.Message}";
                return RedirectToAction("DepartmentEmployees");
            }
        }


        // POST: ManagerController/Delete/5
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteEmployee(int id)
        {
            try
            {
                service.DeleteEmployee(id); 
                return RedirectToAction("DepartmentEmployees");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error deleting employee: {ex.Message}";
                return RedirectToAction("DepartmentEmployees");
            }
        }

        public IActionResult EmployeeLeaves()
        {
            try
            {
                int managerId = GetLoggedInUserId();
                var leaves = service.GetEmployeeLeaves(managerId);
                return View(leaves);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading leaves: {ex.Message}";
                return View("ErrorMessage");
            }
        }

        public IActionResult ApproveLeave(int id)
        {
            try
            {
                service.ApproveLeave(id);
                return RedirectToAction("EmployeeLeaves");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error approving leave: {ex.Message}";
                return RedirectToAction("EmployeeLeaves");
            }
        }

        public IActionResult RejectLeave(int id)
        {
            try
            {
                service.RejectLeave(id);
                return RedirectToAction("EmployeeLeaves");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error rejecting leave: {ex.Message}";
                return RedirectToAction("EmployeeLeaves");
            }
        }

        public IActionResult MyLeaves()
        {
            try
            {
                int managerId = GetLoggedInUserId();
                var leaves = service.GetMyLeaves(managerId);
                return View(leaves);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading your leaves: {ex.Message}";
                return View();
            }
        }

        public IActionResult ApplyLeave()
        {
            ViewBag.LeaveType = db.LeaveType.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult ApplyLeave(LeaveRequest leaverequest)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var user = GetLoggedInUserId();
                    leaverequest.UserId = user;
                    leaverequest.Status = "Pending";

                    int result = service.ApplyLeave(leaverequest);
                    if (result >= 1)
                    {
                        TempData["SuccessMessage"] = "Leave applied successfully!";
                        return RedirectToAction("MyLeaves");
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            var LeaveTypes = db.LeaveType.ToList();
            ViewBag.LeaveType = new SelectList(LeaveTypes, "LeaveId", "LeaveName", leaverequest.LeaveId);

            return View(leaverequest); // ← this ensures old values are preserved
        }


        // GET: ManagerController/Edit/5
        public ActionResult EditLeave(int id)
        {
            var leave = service.GetLeaveById(id);
            if (leave == null)
            {
                TempData["ErrorMessage"] = "Leave is approved or rejected, unable to update leave";
                return RedirectToAction("MyLeaves");
            }
            var LeaveTypes = db.LeaveType.ToList();
            ViewBag.LeaveType = new SelectList(LeaveTypes, "LeaveId", "LeaveName", leave.LeaveId);

            return View(leave);
        }

        [HttpPost]
        //[ActionName("Edit")]
        public IActionResult EditLeave(LeaveRequest leaverequest)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int result = service.UpdateMyLeave(leaverequest);
                    if (result >= 1)
                    {
                        TempData["SuccessMessage"] = "Leave updated successfully";
                        return RedirectToAction("MyLeaves");
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Leave is approved or rejected, unable to update leave.";
                        return RedirectToAction("EditLeave", new { id = leaverequest.RequestId });
                    }

                }

            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            var LeaveTypes = db.LeaveType.ToList();
            ViewBag.LeaveType = new SelectList(LeaveTypes, "LeaveId", "LeaveName", leaverequest.LeaveId);
            return View(leaverequest);
        }

        public ActionResult DeleteL(int id)
        {
            try
            {
                var leave = service.GetLeaveById(id);
                if (leave == null)
                {
                    TempData["ErrorMessage"] = "Leave is approved or rejected, unable to delete leave";
                    return RedirectToAction("MyLeaves");
                }

                return View(leave);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while fetching leave: " + ex.Message;
                return RedirectToAction("MyLeaves");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("DeleteL")]
        public ActionResult DeleteConfirm(int id)
        {
            try
            {
                int result = service.DeleteMyLeave(id);
                if (result >= 1)
                {
                    TempData["SuccessMessage"] = "Leave deleted successfully";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to delete leave";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;

            }
            return RedirectToAction("MyLeaves");
        }



    }
}
