using System;
using System.Collections.Generic;
using Data.Models;

namespace Repositories
{
    public interface IReservationRepository : IRepository<Reservation>
    {
        void AddServiceToReservation(int reservationId, int serviceId, int quantity);
        void RemoveServiceFromReservation(int reservationId, int serviceId);
        IEnumerable<Service> GetServicesByReservation(int reservationId);
    }
}