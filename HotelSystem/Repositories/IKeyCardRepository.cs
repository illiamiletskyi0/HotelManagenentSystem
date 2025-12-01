using System;
using System.Collections.Generic;
using Data.Models;

namespace Repositories
{
    public interface IKeyCardRepository : IRepository<KeyCard>
    {
        void AssignGuest(int keyCardId, int guestId);
        void UnassignGuest(int keyCardId);
    }
}