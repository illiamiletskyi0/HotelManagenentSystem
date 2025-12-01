using Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories
{
    public class PaymentRepository : IRepository<Payment>
    {
        public void Add(Payment entity)
        {
            using (var ctx = new Data.AppDbContext())
            {
                ctx.Payments.Add(entity);
                ctx.SaveChanges();
            }
        }
        public void Delete(int id)
        {
            using (var ctx = new Data.AppDbContext())
            {
                var payment = ctx.Payments.Find(id);
                if (payment != null)
                {
                    ctx.Payments.Remove(payment);
                    ctx.SaveChanges();
                }
            }
        }
        public IEnumerable<Payment> GetAll()
        {
            using (var ctx = new Data.AppDbContext())
            {
                return ctx.Payments.ToList();
            }
        }
        public void Update(Payment entity)
        {
            using (var ctx = new Data.AppDbContext())
            {
                ctx.Payments.Update(entity);
                ctx.SaveChanges();
            }
        }
    }
}
