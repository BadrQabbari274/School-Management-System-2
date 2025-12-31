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
•	Model: String (Required, Max Length: 100)

    •	Student ↔ Laptop (One-to-One):
     */
    public class Laptop
    {
        [Key]
        public int Id { get; set; }
        [Required,MaxLength(100)]
        public string Model { get; set; }

        //Relations

        public int StudentId { get; set; }
        [ForeignKey("StudentId")]
        public Student student { get; set; }
    }
}
