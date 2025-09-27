using System.ComponentModel.DataAnnotations;

namespace Employment_Management_System.Models
{
    public class EmployeesModel
    {
        [Required]
        public int EmployeeId { get; set; }

        [Required]
        public string? EmployeeName { get; set; }

        [Required]
        public string? Department { get; set; }

        [Required]
        public int Salary { get; set; }

        [Required]
        [DataType(DataType.EmailAddress)]
        public string? Email { get; set; }

        [Required]
        public long PhoneNumber { get; set; }

        [Required]
        public string? Gender { get; set; }

        [Required]
        public string? City { get; set; }

        [Required]
        public string? State { get; set; }

        [Required]
        public string? Country { get; set; }

        [Required]

        public DateTime CreatedAt { get; set; }


    }

}
