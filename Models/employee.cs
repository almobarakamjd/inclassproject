using System.ComponentModel.DataAnnotations;

namespace AspProject.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string? Department { get; set; }
        public string? Email { get; set; }
         
        public int? Phone { get; set; }
         
        public float Salary { get; set; }
        public required string password { get;  set; }
        public required string userName { get; set; }
    }
}
