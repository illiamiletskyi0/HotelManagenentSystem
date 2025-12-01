using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class ReservationRepository : IReservationRepository
    {
        public void Add(Reservation entity)
        {
            using (var ctx = new Data.AppDbContext())
            {
                ctx.Reservations.Add(entity);
                ctx.SaveChanges();
            }
        }

        public IEnumerable<Reservation> GetAll()
        {
            using (var ctx = new Data.AppDbContext())
            {
                return ctx.Reservations
                    .ToList();
            }
        }

        public void Update(Reservation entity)
        {
            using (var ctx = new Data.AppDbContext())
            {
                ctx.Reservations.Update(entity);
                ctx.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (var ctx = new Data.AppDbContext())
            {
                var entity = ctx.Reservations.Find(id);
                if (entity != null)
                {
                    ctx.Reservations.Remove(entity);
                    ctx.SaveChanges();
                }
            }
        }

        public void AddServiceToReservation(int reservationId, int serviceId, int quantity)
        {
            using (var ctx = new Data.AppDbContext())
            {
                var reservationService = new ReservationService
                {
                    ReservationId = reservationId,
                    ServiceId = serviceId,
                    ServiceDate = DateTime.Now,
                    Quantity = quantity
                };
                ctx.ReservationServices.Add(reservationService);
                ctx.SaveChanges();
            }
        }

        public void RemoveServiceFromReservation(int reservationId, int serviceId)
        {
            using (var ctx = new Data.AppDbContext())
            {
                var reservationService = ctx.ReservationServices
                    .FirstOrDefault(rs => rs.ReservationId == reservationId && rs.ServiceId == serviceId);
                if (reservationService != null)
                {
                    ctx.ReservationServices.Remove(reservationService);
                    ctx.SaveChanges();
                }
            }
        }

        public IEnumerable<Service> GetServicesByReservation(int reservationId)
        {
            using (var ctx = new Data.AppDbContext())
            {
                return ctx.ReservationServices
                    .Where(rs => rs.ReservationId == reservationId)
                    .Select(rs => rs.Service)
                    .ToList();
            }
        }
    }
}
