using System;
using System.Collections.Generic;
using System.Text;
using Data.Models;

namespace Repositories
{
    public class GuestRepository : IRepository<Guest>
    {
        public void Add(Guest guest)
        {
            using (var ctx = new Data.AppDbContext())
            {
                ctx.Guests.Add(guest);
                ctx.SaveChanges();
            }
        }

        public IEnumerable<Guest> GetAll()
        {
            using (var ctx = new Data.AppDbContext())
            {
                return ctx.Guests.ToList();
            }
        }

        public void Update(Guest guest)
        {
            using (var ctx = new Data.AppDbContext())
            {
                ctx.Guests.Update(guest);
                ctx.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (var ctx = new Data.AppDbContext())
            {
                var guest = ctx.Guests.Find(id);
                if (guest != null)
                {
                    ctx.Guests.Remove(guest);
                    ctx.SaveChanges();
                }
            }
        }
    }
}
