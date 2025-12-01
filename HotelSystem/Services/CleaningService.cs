using System;
using System.Collections.Generic;
using System.Text;
using Services.DTOs;
using Repositories;
using Data.Models;

namespace Services
{
    public class CleaningService
    {
        private readonly CleaningRepository _cleaningRepository = new CleaningRepository();
        public CleaningService()
        {
        }
        public void Add(CleaningDto cleaning)
        {
            _cleaningRepository.Add(new Cleaning
            {
                CleaningType = cleaning.CleaningType,
                ScheduledTime = cleaning.ScheduledTime,
                CompletedTime = cleaning.CompletedTime,
                Status = cleaning.Status,
                HousekeeperId = cleaning.HousekeeperId,
                RoomId = cleaning.RoomId
            });
        }
        public void Update(CleaningDto cleaning)
        {
            _cleaningRepository.Update(new Cleaning
            {
                Id = cleaning.Id.Value,
                CleaningType = cleaning.CleaningType,
                ScheduledTime = cleaning.ScheduledTime,
                CompletedTime = cleaning.CompletedTime,
                Status = cleaning.Status,
                HousekeeperId = cleaning.HousekeeperId,
                RoomId = cleaning.RoomId
            });
        }
        public IEnumerable<CleaningDto> GetAll()
        {
            return  _cleaningRepository.GetAll()
                .Select(cleaning => new CleaningDto
            {
                Id = cleaning.Id,
                CleaningType = cleaning.CleaningType,
                ScheduledTime = cleaning.ScheduledTime,
                CompletedTime = cleaning.CompletedTime,
                Status = cleaning.Status,
                HousekeeperId = cleaning.HousekeeperId,
                RoomId = cleaning.RoomId
            });
        }
        public void Delete(int id)
        {
            _cleaningRepository.Delete(id);
        }
        public void AssignEmployee(int cleaningId, int employeeId)
        {
            _cleaningRepository.AssignEmployee(cleaningId, employeeId);
        }
        public void UnassignEmployee(int cleaningId)
        {
            _cleaningRepository.UnassignEmployee(cleaningId);
        }
    }
}
