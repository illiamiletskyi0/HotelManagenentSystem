using System;
using System.Collections.Generic;
using Data.Models;

namespace Repositories
{
    public interface IGroupRepository : IRepository<Group>
    {
        void AssignConferenceHall(int groupId, int conferenceHallId);
        void UnassignConferenceHall(int groupId);
        void AssignOrganizerGuest(int groupId, int guestId);
        void UnassignOrganizerGuest(int groupId);
    }
}