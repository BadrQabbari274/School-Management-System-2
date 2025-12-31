using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class StudentRepo : IStudentRepo
    {
        private readonly AppSMSDbContext _context;
        StudentRepo(AppSMSDbContext context)
        {
            _context = context;
        }

        public void Addstudent(Student student)
        {
            _context.Students.Add(student);
        }

        public bool DeleteStudentById(int Id)
        {
            var x = _context.Students.Remove(_context.Students.FirstOrDefault(s => s.Id == Id));
            if (x != null) return true;
            return false;
            
        }

        public ICollection<Student> GetAllStudents()
        {
            return _context.Students.Include(l => l.laptop).Include(t => t.Teachers).ToList();
        }

        public int SaveChanges()
        {
            return _context.SaveChanges();
        }

        public void UpdateStudentById(int Id)
        {
            _context.Students.Update(_context.Students.FirstOrDefault(s => s.Id == Id));
        }
    }
}
