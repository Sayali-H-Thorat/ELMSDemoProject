using ELMSDemoProject.Models;
using ELMSDemoProject.Service;
using Microsoft.AspNetCore.Mvc;

namespace ELMSDemoProject.Controllers
{
    public class AdminController : Controller
    {
        private readonly IAdminService service;

        public AdminController(IAdminService adminService)
        {
            service = adminService;
        }

        // === DASHBOARD ===
        public IActionResult Dashboard()
        {
            return View(); // Create Views/Admin/Dashboard.cshtml
        }

        // === DEPARTMENTS ===
        public IActionResult Departments()
        {
            var data = service.GetDepartments();
            return View(data);
        }

        public IActionResult CreateDepartment()
        {
            return View();
        }


        [HttpPost]
        public IActionResult CreateDepartment(Departments d)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    service.AddDepartment(d);
                    TempData["SuccessMessage"] = "Department created successfully.";
                    return RedirectToAction("Departments");
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error creating department: " + ex.Message;
            }
            return View(d);
        }

        public IActionResult EditDepartment(int id)
        {
            var dept = service.GetDepartmentById(id);
            if (dept == null)
            {
                TempData["ErrorMessage"] = "Department not found.";
                return RedirectToAction("Departments");
            }
            return View(dept);
        }

        [HttpPost]
        public IActionResult EditDepartment(Departments dept)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    service.UpdateDepartment(dept);
                    TempData["SuccessMessage"] = "Department updated successfully.";
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error: " + ex.Message;
                }
                return RedirectToAction("Departments");
            }
            return View(dept);
        }

        public IActionResult DeleteDepartment(int id)
        {
            try
            {
                service.DeleteDepartment(id);
                TempData["SuccessMessage"] = "Department deleted successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error deleting department: " + ex.Message;
            }
            return RedirectToAction("Departments");
        }

        // === LEAVE TYPES ===
        public IActionResult LeaveTypes()
        {
            var data = service.GetLeaveTypes();
            return View(data);
        }

        public IActionResult CreateLeaveType()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateLeaveType(LeaveType lt)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    service.AddLeaveType(lt);
                    TempData["SuccessMessage"] = "Leave type created successfully.";
                    return RedirectToAction("LeaveTypes");
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error creating leave type: " + ex.Message;
            }
            return View(lt);
        }

        public IActionResult EditLeaveType(int id)
        {
            var lt = service.GetLeaveTypeById(id);
            if (lt == null)
            {
                TempData["ErrorMessage"] = "Leave type not found.";
                return RedirectToAction("LeaveTypes");
            }
            return View(lt);
        }

        [HttpPost]
        public IActionResult EditLeaveType(LeaveType lt)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    service.UpdateLeaveType(lt);
                    TempData["SuccessMessage"] = "Leave type updated successfully.";
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error: " + ex.Message;
                }
                return RedirectToAction("LeaveTypes");
            }

            return View(lt);
        }

        public IActionResult DeleteLeaveType(int id)
        {
            try
            {
                service.DeleteLeaveType(id);
                TempData["SuccessMessage"] = "Leave type deleted successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error deleting leave type: " + ex.Message;
            }
            return RedirectToAction("LeaveTypes");
        }

        // === EMPLOYEES ===
        public IActionResult Employees()
        {
            var employees = service.GetEmployees();
            return View(employees);
        }

        public IActionResult EditEmployee(int id)
        {
            var emp = service.GetEmployeeById(id);
            if (emp == null)
            {
                TempData["ErrorMessage"] = "Employee not found.";
                return RedirectToAction("Employees");
            }

            ViewBag.Departments = service.GetDepartments(); 
            return View(emp);
        }

        [HttpPost]
        public IActionResult EditEmployee(Users user)
        {
            try
            {
                service.UpdateEmployee(user);
                TempData["SuccessMessage"] = "Employee updated successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error updating employee: " + ex.Message;
            }
            return RedirectToAction("Employees");
        }

        public IActionResult DeleteEmployee(int id)
        {
            try
            {
                service.DeleteEmployee(id);
                TempData["SuccessMessage"] = "Employee deleted successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error deleting employee: " + ex.Message;
            }
            return RedirectToAction("Employees");
        }

        // === ASSIGN MANAGER ROLE ===
        public IActionResult AssignManager(int id)
        {
            try
            {
                service.AssignManagerRole(id);
                TempData["SuccessMessage"] = "Role assigned as Manager successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error assigning role: " + ex.Message;
            }
            return RedirectToAction("Employees");
        }

        public IActionResult ManagerLeaves()
        {
            var leaves = service.GetManagerLeaves();
            return View(leaves);
        }

        public IActionResult ApproveManagerLeave(int id)
        {
            try
            {
                service.ApproveManagerLeave(id);
                TempData["SuccessMessage"] = "Leave approved successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error approving leave: {ex.Message}";
            }
            return RedirectToAction("ManagerLeaves");
        }
        public IActionResult RejectManagerLeave(int id)
        {
            try
            {
                service.RejectManagerLeave(id);
                TempData["SuccessMessage"] = "Leave rejected successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error rejecting leave: {ex.Message}";
            }
            return RedirectToAction("ManagerLeaves");
        }



    }

}
