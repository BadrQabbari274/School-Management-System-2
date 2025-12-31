using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    /*
     
•	Id: Integer (Auto-increment, Primary Key)
•	Name: String (Required, Max Length: 50)
•	Description: String (Optional)

    •	Subject ↔ Teacher (One-to-Many):
     */
    public class Subject
    {
        [Key]
        public int Id {  get; set; }
        [Required,MaxLength(100)]
        public string Name { get; set; }
        public string Description { get; set; }

        //Relations

        public ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
    }
}
