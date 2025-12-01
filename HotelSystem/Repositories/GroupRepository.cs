using System;
using System.Collections.Generic;
using System.Linq;
using Data;
using Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class GroupRepository : IGroupRepository
    {
        public void Add(Group group)
        {
            using (var context = new AppDbContext())
            {
                context.Groups.Add(group);
                context.SaveChanges();
            }
        }

        public void Update(Group group)
        {
            using (var context = new AppDbContext())
            {
                context.Groups.Update(group);
                context.SaveChanges();
            }
        }

        public void Delete(int groupId)
        {
            using (var context = new AppDbContext())
            {
                var group = context.Groups.Find(groupId);
                if (group != null)
                {
                    context.Groups.Remove(group);
                    context.SaveChanges();
                }
            }
        }

        public IEnumerable<Group> GetAll()
        {
            using (var context = new AppDbContext())
            {
                return context.Groups
                    .ToList();
            }
        }

        public void AssignConferenceHall(int groupId, int conferenceHallId)
        {
            using (var context = new AppDbContext())
            {
                var group = context.Groups.Find(groupId);
                var conferenceHall = context.ConferenceHalls.Find(conferenceHallId);
                if (group != null && conferenceHall != null)
                {
                    group.ConferenceHallId = conferenceHallId;
                    context.SaveChanges();
                }
            }
        }

        public void UnassignConferenceHall(int groupId)
        {
            using (var context = new AppDbContext())
            {
                var group = context.Groups.Find(groupId);
                if (group != null)
                {
                    group.ConferenceHallId = null;
                    context.SaveChanges();
                }
            }
        }

        public void AssignOrganizerGuest(int groupId, int guestId)
        {
            using (var context = new AppDbContext())
            {
                var group = context.Groups.Find(groupId);
                var guest = context.Guests.Find(guestId);
                if (group != null && guest != null)
                {
                    group.OrganizerGuestId = guestId;
                    context.SaveChanges();
                }
            }
        }

        public void UnassignOrganizerGuest(int groupId)
        {
            using (var context = new AppDbContext())
            {
                var group = context.Groups.Find(groupId);
                if (group != null)
                {
                    group.OrganizerGuestId = null;
                    context.SaveChanges();
                }
            }
        }
    }
}
