using ELMSDemoProject.Data;
using ELMSDemoProject.Models;
using ELMSDemoProject.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ELMSDemoProject.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService employeeService;
        private readonly ApplicationDbContext db;
        public EmployeeController(IEmployeeService employeeService,ApplicationDbContext db)
        {
            this.employeeService = employeeService;
            this.db = db;
        }
        // GET: EmployeeController
        public ActionResult GetMyLeaves()
        {
            int user = Convert.ToInt32(HttpContext.Session.GetInt32("UserId"));
            if(user==null)
            {
                return RedirectToAction("LoginPage", "Login");
            }
            var leaves = employeeService.GetMyLeaves(user);
            return View(leaves);
        }

        // GET: EmployeeController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: EmployeeController/Create
        public ActionResult ApplyLeave()
        {
            
            ViewBag.LeaveType = db.LeaveType.ToList();
            return View();
        }

        // POST: EmployeeController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ApplyLeave(LeaveRequest leaverequest)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var user = Convert.ToInt32(HttpContext.Session.GetInt32("UserId"));
                    leaverequest.UserId = user;
                    leaverequest.Status = "Pending";

                    int result = employeeService.ApplyLeave(leaverequest);
                    if (result >= 1)
                    {
                        TempData["SuccessMessage"] = "Leave applied successfully!";
                        return RedirectToAction("GetMyLeaves");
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


        // GET: EmployeeController/Edit/5
        public ActionResult Edit(int id)
        {
            var leave = employeeService.GetLeaveById(id);
            if (leave == null)
            {
                return NotFound();
            }
            var LeaveTypes = db.LeaveType.ToList();
            ViewBag.LeaveType = new SelectList(LeaveTypes, "LeaveId", "LeaveName", leave.LeaveId);

            return View(leave);
        }

        // POST: EmployeeController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(LeaveRequest leaverequest)
        {
            try
            {
                if(ModelState.IsValid)
                {
                    int result = employeeService.UpdateLeave(leaverequest);
                    if(result >=1)
                    {
                        TempData["SuccessMessage"] = "Leave updated successfully";
                        return RedirectToAction("GetMyLeaves");
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Leave is approved or rejected, unable to update leave.";
                        return RedirectToAction("Edit", new { id = leaverequest.RequestId });
                    }
                }               
               
            }
            catch(Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;                
            }
            var LeaveTypes = db.LeaveType.ToList();
            ViewBag.LeaveType = new SelectList(LeaveTypes, "LeaveId", "LeaveName", leaverequest.LeaveId);
            return View(leaverequest);
        }

        // GET: EmployeeController/Delete/5
        public ActionResult Delete(int id)
        {
            var leave = employeeService.GetLeaveById(id);
            if(leave ==null)
            {
                return NotFound();
            }
            return View(leave);
        }

        // POST: EmployeeController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public ActionResult DeleteConfirm(int id)
        {
            try
            {
                int result = employeeService.DeleteLeave(id);
                if(result >=1)
                {
                    TempData["SuccessMessage"] = "Leave deleted successfully";
                }
                else
                {
                    TempData["ErrorMessage"] = "Leave is approved or rejected, unable to delete leave.";
                }                    
            }
            catch(Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                
            }
            return RedirectToAction("GetMyLeaves");
        }
    }
}
