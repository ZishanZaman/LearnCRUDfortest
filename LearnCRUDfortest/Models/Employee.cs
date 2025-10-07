using System.ComponentModel.DataAnnotations;

namespace LearnCRUDfortest.Models
{
    public class Employee
    {
        [Key]
        public int? Id { get; set; }
        [Required]
        public string EmpName { get; set; }
        [Required] 
        
        public string EmpFName { get; set; }
        [Required]
        public int? Salary { get; set; }
        [Required]
        public string Gender { get; set; } 
        [Required]
        public string Address { get; set; }
    }
}
