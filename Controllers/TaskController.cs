using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using EmployeeTaskManagement.Data;
using EmployeeTaskManagement.Models;
using System.Data;
using System.Data.SqlClient;

namespace EmployeeTaskManagement.Controllers
{
    public class TaskController : Controller
    {
        private readonly DatabaseHelper _dbHelper;

        public TaskController(DatabaseHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        // GET: Task/Index
        public IActionResult Index()
        {
            List<EmployeeTask> tasks = new List<EmployeeTask>();

            DataTable dt = _dbHelper.ExecuteStoredProcedure("SP_GetAllTasks");

            foreach (DataRow row in dt.Rows)
            {
                tasks.Add(new EmployeeTask
                {
                    TaskId = Convert.ToInt32(row["TaskId"]),
                    TaskTitle = row["TaskTitle"].ToString() ?? string.Empty,
                    Description = row["Description"].ToString(),
                    AssignedDate = Convert.ToDateTime(row["AssignedDate"]),
                    DueDate = row["DueDate"] != DBNull.Value ? Convert.ToDateTime(row["DueDate"]) : null,
                    Status = row["Status"].ToString() ?? "Pending",
                    Priority = row["Priority"].ToString() ?? "Medium",
                    EmployeeId = Convert.ToInt32(row["EmployeeId"]),

                    // Employee details from stored procedure JOIN
                    EmployeeName = row["EmployeeName"].ToString(),
                    Department = row["Department"].ToString()
                });
            }

            return View(tasks);
        }

        // GET: Task/Create
        public IActionResult Create()
        {
            LoadEmployeeDropdown();
            return View();
        }

        // POST: Task/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(EmployeeTask task)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    SqlParameter[] parameters = new SqlParameter[]
                    {
                        new SqlParameter("@TaskTitle", task.TaskTitle),
                        new SqlParameter("@Description", task.Description ?? (object)DBNull.Value),
                        new SqlParameter("@DueDate", task.DueDate ?? (object)DBNull.Value),
                        new SqlParameter("@Status", task.Status),
                        new SqlParameter("@Priority", task.Priority),
                        new SqlParameter("@EmployeeId", task.EmployeeId)
                    };

                    _dbHelper.ExecuteNonQuery("SP_AddTask", parameters);

                    TempData["SuccessMessage"] = "Task created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error: " + ex.Message;
                }
            }

            LoadEmployeeDropdown();
            return View(task);
        }

        // Helper method to load employees dropdown
        private void LoadEmployeeDropdown()
        {
            List<SelectListItem> employees = new List<SelectListItem>();

            DataTable dt = _dbHelper.ExecuteStoredProcedure("SP_GetAllEmployees");

            foreach (DataRow row in dt.Rows)
            {
                employees.Add(new SelectListItem
                {
                    Value = row["EmployeeId"].ToString(),
                    Text = row["EmployeeName"].ToString()
                });
            }

            ViewBag.Employees = employees;
        }
    }
}