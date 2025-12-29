using Microsoft.AspNetCore.Mvc;
using EmployeeTaskManagement.Data;
using System.Data;

namespace EmployeeTaskManagement.Controllers
{
    public class HomeController : Controller
    {
        private readonly DatabaseHelper _dbHelper;

        public HomeController(DatabaseHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public IActionResult Index()
        {
            try
            {
                // Get dashboard statistics from stored procedure
                DataTable dt = _dbHelper.ExecuteStoredProcedure("SP_GetDashboardStats");

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    ViewBag.TotalEmployees = row["TotalEmployees"] != DBNull.Value ? row["TotalEmployees"] : 0;
                    ViewBag.TotalTasks = row["TotalTasks"] != DBNull.Value ? row["TotalTasks"] : 0;
                    ViewBag.PendingTasks = row["PendingTasks"] != DBNull.Value ? row["PendingTasks"] : 0;
                    ViewBag.InProgressTasks = row["InProgressTasks"] != DBNull.Value ? row["InProgressTasks"] : 0;
                    ViewBag.CompletedTasks = row["CompletedTasks"] != DBNull.Value ? row["CompletedTasks"] : 0;
                }
                else
                {
                    // Default values if no data
                    ViewBag.TotalEmployees = 0;
                    ViewBag.TotalTasks = 0;
                    ViewBag.PendingTasks = 0;
                    ViewBag.InProgressTasks = 0;
                    ViewBag.CompletedTasks = 0;
                }
            }
            catch (Exception ex)
            {
                // Handle errors gracefully
                ViewBag.ErrorMessage = "Error loading dashboard: " + ex.Message;
                ViewBag.TotalEmployees = 0;
                ViewBag.TotalTasks = 0;
                ViewBag.PendingTasks = 0;
                ViewBag.InProgressTasks = 0;
                ViewBag.CompletedTasks = 0;
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}