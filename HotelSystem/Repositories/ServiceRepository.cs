using System;
using System.Collections.Generic;
using System.Text;
using Data.Models;

namespace Repositories
{
    public class ServiceRepository : IRepository<Service>
    {
        public void Add(Service service)
        {
            using (var ctx = new Data.AppDbContext())
            {
                ctx.Services.Add(service);
                ctx.SaveChanges();
            }
        }
        public IEnumerable<Service> GetAll()
        {
            using (var ctx = new Data.AppDbContext())
            {
                return ctx.Services.ToList();
            }
        }
        public void Update(Service service)
        {
            using (var ctx = new Data.AppDbContext())
            {
                ctx.Services.Update(service);
                ctx.SaveChanges();
            }
        }
        public void Delete(int id)
        {
            using (var ctx = new Data.AppDbContext())
            {
                var service = ctx.Services.Find(id);
                if (service != null)
                {
                    ctx.Services.Remove(service);
                    ctx.SaveChanges();
                }
            }
        }
    }
}
