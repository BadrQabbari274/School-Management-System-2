using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    /*
     
•	Id: Integer (Auto-increment, Primary Key)
•	Name: String (Required, Max Length: 100)
•	Email: String (Required, Valid Email Address format)

    •	Student ↔ Teacher (Many-to-Many): 
    •	Student ↔ Laptop (One-to-One):
     */
    public class Student
    {
        [Key]
        public int Id { get; set; }
        [Required,MaxLength(100)]
        public string Name { get; set; }
        [Required,EmailAddress]
        public string EmailAddress { get; set; }

        // Relations

        public int ?LaptopId { get; set; }
        [ForeignKey("LaptopId")]
        public Laptop? laptop { get; set; }

        public ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
    }
}
