using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class SubjectRepo : ISubjectRepo
    {
        private readonly AppSMSDbContext _context;
        SubjectRepo(AppSMSDbContext context)
        {
            _context = context;
        }

        public void AddSubject(Subject subject)
        {
            throw new NotImplementedException();
        }

        public int SaveChanges()
        {
            return _context.SaveChanges();
        }
    }
}
