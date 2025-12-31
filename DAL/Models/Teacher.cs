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
•	Phone: String (Optional)

    •	Student ↔ Teacher (Many-to-Many): 
    •	Subject ↔ Teacher (One-to-Many):
     */
    public class Teacher
    {
        [Key]
        public int Id { get; set; }
        [Required,MaxLength(100)]
        public string Name { get; set; }
        [Required,EmailAddress]
        public string EmailAddress { get; set; }
        public string Phone {  get; set; }

        // Relations
        public int SubjectId { get; set; }
        [ForeignKey("SubjectId")]
        public Subject subject { get; set; }

        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
