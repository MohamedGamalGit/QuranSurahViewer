using ForTest.Data;
using ForTest.Interfaces;
using System.Collections;

namespace ForTest.Services
{
    public class Repository<T> : IRepository<T> where T : class
    {
        public ProjectsDbContext _context { get; set; }
        public Repository(ProjectsDbContext context)
        {
            _context = context;
        }
        public int Add(T item)
        {
            _context.Set<T>().Add(item);       // مجرد إضافة للـ DbSet
            return _context.SaveChanges();     // حفظ ورجوع عدد الصفوف المتأثرة
        }

        public void Delete(T item)
        {
            _context.Set<T>().Add(item);       // مجرد إضافة للـ DbSet
            _context.SaveChanges();     
        }

        public void Edit(T item)
        {
            _context.Set<T>().Update(item);       // مجرد إضافة للـ DbSet
            _context.SaveChanges();
        }

        public T Get(int id)
        {
            return  _context.Set<T>().Find(id);       // مجرد إضافة للـ DbSet
        }

        public List<T> GetAll()
        {
            return _context.Set<T>().ToList();       // مجرد إضافة للـ DbSet
        }
    }
}
