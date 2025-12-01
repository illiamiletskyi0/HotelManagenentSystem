using System;
using System.Collections.Generic;
using Data.Models;

namespace Repositories
{
    public interface IMaintenanceRequestRepository : IRepository<MaintenanceRequest>
    {
        void AssignEmployee(int maintenanceRequestId, int employeeId);

        void UnassignEmployee(int maintenanceRequestId);

        void AssignGuest(int maintenanceRequestId, int guestId);

        void UnassignGuest(int maintenanceRequestId);
    }
}