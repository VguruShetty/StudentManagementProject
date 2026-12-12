using System.ComponentModel.DataAnnotations;

namespace Student.API.Models
{
    public class Students
    {
        [Key]
        public int EmpId { get; set; }
        [Required]
        [MaxLength(50)]
        public string EmployeeFirstName { get; set; }
        [MaxLength(50)]
        public string EmployeeMiddleName { get; set; }
        [MaxLength(50)]
        [Required]
        public string EmployeeLastName { get; set; }
        [MaxLength(10)]
        public string Gender { get; set; }
        [Required]
        [MaxLength(50)]
        [EmailAddress]
        public string EmployeeEmail { get; set; }
        [Required]
        [Phone]
        public string PhoneNumber { get; set; }
        [Required]
        public DateTime DOB { get; set; }
        [Required]
        [MaxLength(200)]        
        public string EmployeeAddress { get; set; }
        [Required]
        [MaxLength(50)]
        public string Department { get; set; }
        [Required]
        [MaxLength(100)]
        public string Designation { get; set; } = string.Empty;
        [Required]
        public decimal Salary { get; set; }
        [Required]
        public DateTime JoiningDate { get; set; }
        [Required]
        public DateTime CreatedDate { get; set; }
        [Required]
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime? UpdatedDate { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
