using System;
using System.Collections.Generic;
using System.Text;
using Repositories;
using Services.DTOs;

namespace Services
{
    public class GuestService
    {
        private readonly GuestRepository _guestRepository = new GuestRepository();
        public GuestService()
        {
        }

        public void Add(GuestDto guest)
        {
            _guestRepository.Add(new Data.Models.Guest()
            {
                FirstName = guest.FirstName,
                LastName = guest.LastName,
                PhoneNumber = guest.PhoneNumber,
                Email = guest.Email,
                PassportDetails = guest.PassportDetails,
                Country = guest.Country,
                Status = guest.Status
            });
        }

        public IEnumerable<GuestDto> GetAll()
        {
            var guests = _guestRepository.GetAll();
            return guests.Select(guest => new GuestDto()
            {
                Id = guest.Id,
                FirstName = guest.FirstName,
                LastName = guest.LastName,
                PhoneNumber = guest.PhoneNumber,
                Email = guest.Email,
                PassportDetails = guest.PassportDetails,
                Country = guest.Country,
                Status = guest.Status
            });
        }

        public void Update(GuestDto guest)
        {
            _guestRepository.Update(new Data.Models.Guest()
            {
                Id = guest.Id.Value,
                FirstName = guest.FirstName,
                LastName = guest.LastName,
                PhoneNumber = guest.PhoneNumber,
                Email = guest.Email,
                PassportDetails = guest.PassportDetails,
                Country = guest.Country,
                Status = guest.Status
            });
        }

        public void Delete(int id)
        {
            _guestRepository.Delete(id);
        }
    }
}
