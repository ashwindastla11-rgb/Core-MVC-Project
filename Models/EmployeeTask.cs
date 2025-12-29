using System.ComponentModel.DataAnnotations;

namespace EmployeeTaskManagement.Models
{
    public class EmployeeTask
    {
        [Key]
        public int TaskId { get; set; }

        [Required(ErrorMessage = "Task title is required")]
        [StringLength(200)]
        [Display(Name = "Task Title")]
        public string TaskTitle { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Display(Name = "Assigned Date")]
        [DataType(DataType.Date)]
        public DateTime AssignedDate { get; set; } = DateTime.Now;

        [Display(Name = "Due Date")]
        [DataType(DataType.Date)]
        public DateTime? DueDate { get; set; }

        [Required]
        public string Status { get; set; } = "Pending";

        [Required]
        public string Priority { get; set; } = "Medium";

        [Required(ErrorMessage = "Please select an employee")]
        [Display(Name = "Assigned To")]
        public int EmployeeId { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime ModifiedDate { get; set; } = DateTime.Now;

        // Employee details for display (from JOIN in stored procedure)
        public string? EmployeeName { get; set; }
        public string? Department { get; set; }
    }
}