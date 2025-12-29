using Microsoft.AspNetCore.Mvc;
using EmployeeTaskManagement.Data;
using EmployeeTaskManagement.Models;
using System.Data;
using System.Data.SqlClient;

namespace EmployeeTaskManagement.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly DatabaseHelper _dbHelper;

        public EmployeeController(DatabaseHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        // GET: Employee/Index
        public IActionResult Index()
        {
            List<Employee> employees = new List<Employee>();

            DataTable dt = _dbHelper.ExecuteStoredProcedure("SP_GetAllEmployees");

            foreach (DataRow row in dt.Rows)
            {
                employees.Add(new Employee
                {
                    EmployeeId = Convert.ToInt32(row["EmployeeId"]),
                    EmployeeName = row["EmployeeName"].ToString(),
                    Email = row["Email"].ToString(),
                    Department = row["Department"].ToString(),
                    PhoneNumber = row["PhoneNumber"].ToString(),
                    JoiningDate = Convert.ToDateTime(row["JoiningDate"])
                });
            }

            return View(employees);
        }

        // GET: Employee/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Employee/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    SqlParameter[] parameters = new SqlParameter[]
                    {
                        new SqlParameter("@EmployeeName", employee.EmployeeName),
                        new SqlParameter("@Email", employee.Email),
                        new SqlParameter("@Department", employee.Department),
                        new SqlParameter("@PhoneNumber", employee.PhoneNumber ?? (object)DBNull.Value),
                        new SqlParameter("@JoiningDate", employee.JoiningDate)
                    };

                    _dbHelper.ExecuteNonQuery("SP_AddEmployee", parameters);

                    TempData["SuccessMessage"] = "Employee added successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error: " + ex.Message;
                }
            }

            return View(employee);
        }

        // GET: Employee/Details/5
        public IActionResult Details(int id)
        {
            try
            {
                // Get all employees
                DataTable dt = _dbHelper.ExecuteStoredProcedure("SP_GetAllEmployees");

                // Filter by ID
                DataRow[] rows = dt.Select($"EmployeeId = {id}");

                if (rows.Length == 0)
                {
                    TempData["ErrorMessage"] = "Employee not found!";
                    return RedirectToAction(nameof(Index));
                }

                DataRow row = rows[0];
                Employee employee = new Employee
                {
                    EmployeeId = Convert.ToInt32(row["EmployeeId"]),
                    EmployeeName = row["EmployeeName"].ToString() ?? string.Empty,
                    Email = row["Email"].ToString() ?? string.Empty,
                    Department = row["Department"].ToString() ?? string.Empty,
                    PhoneNumber = row["PhoneNumber"].ToString() ?? string.Empty,
                    JoiningDate = Convert.ToDateTime(row["JoiningDate"]),
                    IsActive = true
                };

                return View(employee);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }
    }
}