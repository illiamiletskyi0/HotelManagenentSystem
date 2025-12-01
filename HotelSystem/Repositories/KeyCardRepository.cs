using System;
using System.Collections.Generic;
using System.Linq;
using Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class KeyCardRepository : IKeyCardRepository
    {
        public void Add(KeyCard keyCard)
        {
            using (var ctx = new Data.AppDbContext())
            {
                ctx.KeyCards.Add(keyCard);
                ctx.SaveChanges();
            }
        }

        public IEnumerable<KeyCard> GetAll()
        {
            using (var ctx = new Data.AppDbContext())
            {
                return ctx.KeyCards
                    .Include(k => k.Guest)
                    .ToList();
            }
        }

        public void Update(KeyCard keyCard)
        {
            using (var ctx = new Data.AppDbContext())
            {
                ctx.KeyCards.Update(keyCard);
                ctx.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (var ctx = new Data.AppDbContext())
            {
                var keyCard = ctx.KeyCards.Find(id);
                if (keyCard != null)
                {
                    ctx.KeyCards.Remove(keyCard);
                    ctx.SaveChanges();
                }
            }
        }

        public void AssignGuest(int keyCardId, int guestId)
        {
            using (var ctx = new Data.AppDbContext())
            {
                var keyCard = ctx.KeyCards.Find(keyCardId);
                if (keyCard != null)
                {
                    keyCard.GuestId = guestId;
                    ctx.SaveChanges();
                }
            }
        }

        public void UnassignGuest(int keyCardId)
        {
            using (var ctx = new Data.AppDbContext())
            {
                var keyCard = ctx.KeyCards.Find(keyCardId);
                if (keyCard != null)
                {
                    keyCard.GuestId = null;
                    ctx.SaveChanges();
                }
            }
        }
    }
}
