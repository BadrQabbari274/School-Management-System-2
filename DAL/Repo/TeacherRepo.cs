using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class TeacherRepo : ITeacherRepo
    {
        private readonly AppSMSDbContext _context;
        TeacherRepo(AppSMSDbContext context)
        {
            _context = context;
        }

        public void AddTeacher(Teacher teacher)
        {
            throw new NotImplementedException();
        }

        public Teacher GetTeacherById(int Id)
        {
            throw new NotImplementedException();
        }

        public int SaveChanges()
        {
           return _context.SaveChanges();
        }
    }
}
