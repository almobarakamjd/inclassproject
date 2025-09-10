using System.ComponentModel.DataAnnotations;

namespace AspProject.Models
{
    public class employee
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string? Department { get; set; }
        public string? Email { get; set; }
         
        public string? Phone { get; set; }
         
        public float Salary { get; set; }
        public int CategoryId { get; internal set; }
    }
}
