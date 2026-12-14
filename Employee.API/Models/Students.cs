using System.ComponentModel.DataAnnotations;

namespace Student.API.Models
{
    public class Students
    {
        [Key]
        public int StudentId { get; set; }
        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;
        [MaxLength(50)]
        public string MiddleName { get; set; }
        [MaxLength(50)]
        [Required]
        public string LastName { get; set; } = string.Empty;
        [MaxLength(10)]
        public string Gender { get; set; }
        [Required]
        [MaxLength(50)]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [Phone]
        [MaxLength(15)]
        public string PhoneNumber { get; set; }
        [Required]
        public DateTime DOB { get; set; }
        [MaxLength(200)]        
        public string? Address { get; set; }
        [Required]
        [MaxLength(50)]
        public string Course { get; set; } = string.Empty;
        [Required]
        public DateTime AdmissionDate { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }
    }
}
