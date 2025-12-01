using Data;
using Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class RoomRepository : IRepository<Room>
    {
        public void Add(Room room)
        {
            using (var ctx = new AppDbContext())
            {
                ctx.Rooms.Add(room);
                ctx.SaveChanges();
            }
        }

        public IEnumerable<Room> GetAll()
        {
            using (var ctx = new AppDbContext())
            {
                return ctx.Rooms.ToList();
            }
        }

        public void Update(Room room)
        {
            using (var ctx = new AppDbContext())
            {
                ctx.Rooms.Update(room);
                ctx.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (var ctx = new AppDbContext())
            {
                var room = ctx.Rooms.Find(id);
                if (room != null)
                {
                    ctx.Rooms.Remove(room);
                    ctx.SaveChanges();
                }
            }
        }
    }
}
