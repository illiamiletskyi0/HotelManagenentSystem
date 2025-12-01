using Azure.Core;
using Data.Models;
using Repositories;
using Services.DTOs;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Services
{
    public class MaintenanceRequestService
    {
        private readonly MaintenanceRequestRepository _maintenanceRequestRepository = new MaintenanceRequestRepository();
        public MaintenanceRequestService()
        {
        }

        public void Add(MaintenanceRequestDto request)
        {
            _maintenanceRequestRepository.Add(new MaintenanceRequest()
            {
                ProblemDescription = request.ProblemDescription,
                Priority = request.Priority,
                Status = request.Status,
                CreatedTime = request.CreatedTime,
                ClosedTime = request.ClosedTime,
                RoomId = request.RoomId,
                TechnicianId = request.TechnicianId,
                GuestId = request.GuestId
            });
        }
        public void Update(MaintenanceRequestDto request)
        {
            _maintenanceRequestRepository.Update(new MaintenanceRequest()
            {
                Id = request.Id.Value,
                ProblemDescription = request.ProblemDescription,
                Priority = request.Priority,
                Status = request.Status,
                CreatedTime = request.CreatedTime,
                ClosedTime = request.ClosedTime,
                RoomId = request.RoomId,
                TechnicianId = request.TechnicianId,
                GuestId = request.GuestId
            });
        }
        public void Delete(int Id) 
        {
            _maintenanceRequestRepository.Delete(Id);
        }
        public IEnumerable<MaintenanceRequestDto> GetAll()
        {
            return _maintenanceRequestRepository.GetAll()
                .Select(request => new MaintenanceRequestDto()
                {
                    Id = request.Id,
                    ProblemDescription = request.ProblemDescription,
                    Priority = request.Priority,
                    Status = request.Status,
                    CreatedTime = request.CreatedTime,
                    ClosedTime = request.ClosedTime,
                    RoomId = request.RoomId,
                    TechnicianId = request.TechnicianId,
                    GuestId = request.GuestId
                });
        }
        public void AssignTechnician(int requestId, int employeeId)
        {
            _maintenanceRequestRepository.AssignEmployee(requestId, employeeId);
        }
        public void UnassignTechnician(int requestId)
        {
            _maintenanceRequestRepository.UnassignEmployee(requestId);
        }
        public void AssignGuest(int requestId, int guestId)
        {
            _maintenanceRequestRepository.AssignGuest(requestId, guestId);
        }
        public void UnassignGuest(int requestId)
        {
            _maintenanceRequestRepository.UnassignGuest(requestId);
        }
    }
}
