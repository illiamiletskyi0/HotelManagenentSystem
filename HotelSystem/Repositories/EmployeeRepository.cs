using System;
using System.Collections.Generic;
using System.Text;
using Data.Models;

namespace Repositories
{
    public class EmployeeRepository : IRepository<Employee>
    {
        public void Add(Employee employee)
        {
            using (var ctx = new Data.AppDbContext())
            {
                ctx.Employees.Add(employee);
                ctx.SaveChanges();
            }
        }
        public IEnumerable<Employee> GetAll()
        {
            using (var ctx = new Data.AppDbContext())
            {
                return ctx.Employees.ToList();
            }
        }
        public void Update(Employee employee)
        {
            using (var ctx = new Data.AppDbContext())
            {
                ctx.Employees.Update(employee);
                ctx.SaveChanges();
            }
        }
        public void Delete(int id)
        {
            using (var ctx = new Data.AppDbContext())
            {
                var employee = ctx.Employees.Find(id);
                if (employee != null)
                {
                    ctx.Employees.Remove(employee);
                    ctx.SaveChanges();
                }
            }
        }
    }
}
