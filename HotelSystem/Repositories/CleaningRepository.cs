using System;
using System.Collections.Generic;
using System.Linq;
using Data;
using Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class CleaningRepository : ICleaningRepository
    {
        public void Add(Cleaning cleaning)
        {
            using (var context = new AppDbContext())
            {
                context.Cleanings.Add(cleaning);
                context.SaveChanges();
            }
        }

        public void Update(Cleaning cleaning)
        {
            using (var context = new AppDbContext())
            {
                context.Cleanings.Update(cleaning);
                context.SaveChanges();
            }
        }

        public void Delete(int cleaningId)
        {
            using (var context = new AppDbContext())
            {
                var cleaning = context.Cleanings.Find(cleaningId);
                if (cleaning != null)
                {
                    context.Cleanings.Remove(cleaning);
                    context.SaveChanges();
                }
            }
        }

        public IEnumerable<Cleaning> GetAll()
        {
            using (var context = new AppDbContext())
            {
                return context.Cleanings
                    .ToList();
            }
        }

        public void AssignEmployee(int cleaningId, int employeeId)
        {
            using (var context = new AppDbContext())
            {
                var cleaning = context.Cleanings.Find(cleaningId);
                var employee = context.Employees.Find(employeeId);
                if (cleaning != null && employee != null)
                {
                    cleaning.HousekeeperId = employeeId;
                    context.SaveChanges();
                }
            }
        }

        public void UnassignEmployee(int cleaningId)
        {
            using (var context = new AppDbContext())
            {
                var cleaning = context.Cleanings.Find(cleaningId);
                if (cleaning != null)
                {
                    cleaning.HousekeeperId = null;
                    context.SaveChanges();
                }
            }
        }
    }
}
