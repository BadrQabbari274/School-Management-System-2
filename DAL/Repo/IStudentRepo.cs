using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    /*
     
     	POST /api/students
•	Add a new student.
•	This operation must also assign existing teachers and create a new laptop entry for the student.(Optional)
•	Returns: 200 OK on success or 400 Bad Request for validation errors.

	GET /api/students
•	Get all students, including their assigned teachers and laptop information
•	Returns: 200 OK or 404 Not Found if the student does not exist

	PUT /api/students/{id}
•	Update a student's basic information 
•	Update their laptop details, and also modify the assigned teachers for that student (optional).
•	Returns: 200 OK or 404 Not Found if the student does not exist.

	DELETE /api/students/{id}
•	Delete a specific student.
•	Returns: 200 OK or 404 Not Found if the student does not exist.
*/
    public interface IStudentRepo
    {
        public void Addstudent(Student student);
        public IEnumerable<Student> GetAllStudents();
        public void UpdateStudentById(int Id);
        public void DeleteStudentById(int Id);
        public int SaveChanges();
    }
}
