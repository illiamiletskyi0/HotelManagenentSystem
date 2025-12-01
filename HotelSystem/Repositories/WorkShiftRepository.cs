using System;
using System.Collections.Generic;
using System.Text;
using Data;
using Data.Models;

namespace Repositories
{
    public class WorkShiftRepository : IRepository<WorkShift>
    {
        public void Add(WorkShift entity)
        {
            using (var ctx = new AppDbContext())
            {
                ctx.WorkShifts.Add(entity);
                ctx.SaveChanges();
            }
        }
        public void Delete(int id)
        {
            using (var ctx = new AppDbContext())
            {
                var entity = ctx.WorkShifts.Find(id);
                if (entity != null)
                {
                    ctx.WorkShifts.Remove(entity);
                    ctx.SaveChanges();
                }
            }
        }
        public IEnumerable<WorkShift> GetAll()
        {
            using (var ctx = new AppDbContext())
            {
                return ctx.WorkShifts.ToList();
            }
        }
        public void Update(WorkShift entity)
        {
            using (var ctx = new AppDbContext())
            {
                ctx.WorkShifts.Update(entity);
                ctx.SaveChanges();
            }
        }
    }
}
