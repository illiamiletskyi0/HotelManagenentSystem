using System;
using System.Collections.Generic;
using System.Text;
using Repositories;
using Services.DTOs;
using Data.Models;

namespace Services
{
    public class ReservationService
    {
        private readonly ReservationRepository _reservationRepository = new ReservationRepository();
        public ReservationService()
        {
        }
        public void Add(ReservationDto reservation)
        {
            _reservationRepository.Add(new Reservation()
            {
                CheckInDate = reservation.CheckInDate,
                CheckOutDate = reservation.CheckOutDate,
                TariffType = reservation.TariffType,
                Status = reservation.Status,
                GuestCount = reservation.GuestCount,
                SpecialRequests = reservation.SpecialRequests,
                BookingSource = reservation.BookingSource,
                RoomId = reservation.RoomId,
                GuestId = reservation.GuestId
            });
        }
        public void Update(ReservationDto reservation)
        {
            _reservationRepository.Update(new Reservation()
            {
                Id = reservation.Id.Value,
                CheckInDate = reservation.CheckInDate,
                CheckOutDate = reservation.CheckOutDate,
                TariffType = reservation.TariffType,
                Status = reservation.Status,
                GuestCount = reservation.GuestCount,
                SpecialRequests = reservation.SpecialRequests,
                BookingSource = reservation.BookingSource,
                RoomId = reservation.RoomId,
                GuestId = reservation.GuestId
            });
        }
        public void Delete(ReservationDto reservation) 
        {
            _reservationRepository.Delete(reservation.Id.Value);
        }
        public IEnumerable<ReservationDto> GetAll()
        {
            var reservations = _reservationRepository.GetAll();
            return reservations.Select(reservation => new ReservationDto()
            {
                Id = reservation.Id,
                CheckInDate = reservation.CheckInDate,
                CheckOutDate = reservation.CheckOutDate,
                TariffType = reservation.TariffType,
                Status = reservation.Status,
                GuestCount = reservation.GuestCount,
                SpecialRequests = reservation.SpecialRequests,
                BookingSource = reservation.BookingSource,
                RoomId = reservation.RoomId,
                GuestId = reservation.GuestId
            });
        }

        public void AddServiceToReservation(int reservationId, int serviceId, int quantity)
        {
            _reservationRepository.AddServiceToReservation(reservationId, serviceId, quantity);
        }
        public void RemoveServiceFromReservation(int reservationId, int serviceId)
        {
            _reservationRepository.RemoveServiceFromReservation(reservationId, serviceId);
        }
        public IEnumerable<Service> GetServicesByReservation(int reservationId)
        {
            return _reservationRepository.GetServicesByReservation(reservationId);
        }
    }
}
