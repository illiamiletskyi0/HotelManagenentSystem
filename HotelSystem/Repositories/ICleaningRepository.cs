using System;
using System.Collections.Generic;
using Data.Models;

namespace Repositories
{
    public interface ICleaningRepository : IRepository<Cleaning>
    {
        void AssignEmployee(int cleaningId, int employeeId);
        void UnassignEmployee(int cleaningId);
    }
}