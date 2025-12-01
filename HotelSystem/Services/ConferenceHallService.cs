using System;
using System.Collections.Generic;
using System.Text;
using Data.Models;
using Repositories;
using Services.DTOs;

namespace Services
{
    public class ConferenceHallService
    {
        private readonly ConferenceHallRepository _conferenceHallRepository = new ConferenceHallRepository();
        public ConferenceHallService()
        {
        }

        public void Add(ConferenceHallDto conferenceHall)
        {
            _conferenceHallRepository.Add(new ConferenceHall
            {
                HallName = conferenceHall.HallName,
                Capacity = conferenceHall.Capacity,
                Description = conferenceHall.Description,
                Equipment = conferenceHall.Equipment,
                RentalCost = conferenceHall.RentalCost,
                Status = conferenceHall.Status
            });
        }
        public IEnumerable<ConferenceHallDto> GetAll() 
        {
            return _conferenceHallRepository.GetAll()
                .Select(ch => new ConferenceHallDto
            {
                Id = ch.Id,
                HallName = ch.HallName,
                Capacity = ch.Capacity,
                Description = ch.Description,
                Equipment = ch.Equipment,
                RentalCost = ch.RentalCost,
                Status = ch.Status
            });
        }

        public void Update(ConferenceHallDto conferenceHall)
        {
            _conferenceHallRepository.Update(new ConferenceHall
            {
                Id = conferenceHall.Id,
                HallName = conferenceHall.HallName,
                Capacity = conferenceHall.Capacity,
                Description = conferenceHall.Description,
                Equipment = conferenceHall.Equipment,
                RentalCost = conferenceHall.RentalCost,
                Status = conferenceHall.Status
            });
        }

        public void Delete(int conferenceHallId)
        {
            _conferenceHallRepository.Delete(conferenceHallId);
        }
    }
}
