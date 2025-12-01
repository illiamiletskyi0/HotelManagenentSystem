using System;
using System.Collections.Generic;
using System.Linq;
using Data;
using Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class MaintenanceRequestRepository : IMaintenanceRequestRepository
    {
        public void Add(MaintenanceRequest maintenanceRequest)
        {
            using (var context = new AppDbContext())
            {
                context.MaintenanceRequests.Add(maintenanceRequest);
                context.SaveChanges();
            }
        }

        public void Update(MaintenanceRequest maintenanceRequest)
        {
            using (var context = new AppDbContext())
            {
                context.MaintenanceRequests.Update(maintenanceRequest);
                context.SaveChanges();
            }
        }

        public void Delete(int maintenanceRequestId)
        {
            using (var context = new AppDbContext())
            {
                var maintenanceRequest = context.MaintenanceRequests.Find(maintenanceRequestId);
                if (maintenanceRequest != null)
                {
                    context.MaintenanceRequests.Remove(maintenanceRequest);
                    context.SaveChanges();
                }
            }
        }

        public IEnumerable<MaintenanceRequest> GetAll()
        {
            using (var context = new AppDbContext())
            {
                return context.MaintenanceRequests
                    .ToList();
            }
        }

        public void AssignEmployee(int maintenanceRequestId, int employeeId)
        {
            using (var context = new AppDbContext())
            {
                var maintenanceRequest = context.MaintenanceRequests.Find(maintenanceRequestId);
                var employee = context.Employees.Find(employeeId);
                if (maintenanceRequest != null && employee != null)
                {
                    maintenanceRequest.TechnicianId = employeeId;
                    context.SaveChanges();
                }
            }
        }

        public void UnassignEmployee(int maintenanceRequestId)
        {
            using (var context = new AppDbContext())
            {
                var maintenanceRequest = context.MaintenanceRequests.Find(maintenanceRequestId);
                if (maintenanceRequest != null)
                {
                    maintenanceRequest.TechnicianId = null;
                    context.SaveChanges();
                }
            }
        }

        public void AssignGuest(int maintenanceRequestId, int guestId)
        {
            using (var context = new AppDbContext())
            {
                var maintenanceRequest = context.MaintenanceRequests.Find(maintenanceRequestId);
                var guest = context.Guests.Find(guestId);
                if (maintenanceRequest != null && guest != null)
                {
                    maintenanceRequest.GuestId = guestId;
                    context.SaveChanges();
                }
            }
        }

        public void UnassignGuest(int maintenanceRequestId)
        {
            using (var context = new AppDbContext())
            {
                var maintenanceRequest = context.MaintenanceRequests.Find(maintenanceRequestId);
                if (maintenanceRequest != null)
                {
                    maintenanceRequest.GuestId = null;
                    context.SaveChanges();
                }
            }
        }
    }
}
