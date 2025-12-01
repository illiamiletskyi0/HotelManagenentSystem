using Data;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories
{
    public class ConferenceHallRepository : IRepository<ConferenceHall>
    {
        public void Add(ConferenceHall entity)
        {
            using (var ctx = new AppDbContext())
            {
                ctx.ConferenceHalls.Add(entity);
                ctx.SaveChanges();
            }
        }
        public void Delete(int id)
        {
            using (var ctx = new AppDbContext())
            {
                var entity = ctx.ConferenceHalls.Find(id);
                if (entity != null)
                {
                    ctx.ConferenceHalls.Remove(entity);
                    ctx.SaveChanges();
                }
            }
        }
        public IEnumerable<ConferenceHall> GetAll()
        {
            using (var ctx = new AppDbContext())
            {
                return ctx.ConferenceHalls.ToList();
            }
        }
        public void Update(ConferenceHall entity)
        {
            using (var ctx = new AppDbContext())
            {
                ctx.ConferenceHalls.Update(entity);
                ctx.SaveChanges();
            }
        }
    }
}
