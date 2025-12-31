using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    /*
     
     	POST /api/subjects
•	Add a new subject.
•	Returns: 200 OK on success or 400 Bad Request for validation errors.

*/
    public interface ISubjectRepo
    {
        public void AddSubject(Subject subject);
        public int SaveChanges();

    }
}
