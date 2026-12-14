using System.ComponentModel.DataAnnotations;
namespace EmployeeManagerApp.Models
{
    public class Employee // Table name
    {// every data is a column name/

        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        public string Position { get; set; }

        [Range(1, 1000000)]
        public decimal Salary { get; set; }

        public decimal CalculateAnnualBonus()
        {
            if (Salary<0)
            {
                throw new ArgumentException("Salary cannot be negative.");
            }
            return Salary * 0.10m;
        }
    }
}
