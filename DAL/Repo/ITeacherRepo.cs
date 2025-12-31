using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    /*
     
     	POST /api/teachers
•	Add a new teacher
•	Assign Existing subject to teacher (optional).
•	Returns: 200 OK or 400 Bad Request for validation errors.

	GET /api/teachers/{id}
•	Get all teachers along with their assigned subjects.
*/
    public interface ITeacherRepo
    {
        public void AddTeacher(Teacher teacher);
        public Teacher GetTeacherById(int Id);
        public int SaveChanges();
    }
}
