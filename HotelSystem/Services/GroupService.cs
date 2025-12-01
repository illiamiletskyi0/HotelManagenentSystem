using System;
using System.Collections.Generic;
using System.Text;
using Repositories;
using Services.DTOs;
using Data.Models;

namespace Services
{
    public class GroupService
    {
        private readonly GroupRepository _groupRepository = new GroupRepository();
        public GroupService()
        {
        }
        public void Add(GroupDto group)
        {
            Group newGroup = new Group()
            {
                GroupName = group.GroupName,
                NumberOfPeople = group.NumberOfPeople,
                Status = group.Status,
                TechnicalRequirements = group.TechnicalRequirements,
                EventStartTime = group.EventStartTime,
                EventEndTime = group.EventEndTime,
                ConferenceHallId = group.ConferenceHallId,
                OrganizerGuestId = group.OrganizerGuestId
            };
            _groupRepository.Add(newGroup);
        }
        public IEnumerable<GroupDto> GetAll()
        {
            var groups = _groupRepository.GetAll();
            return groups.Select(group => new GroupDto()
            {
                Id = group.Id,
                GroupName = group.GroupName,
                NumberOfPeople = group.NumberOfPeople,
                Status = group.Status,
                TechnicalRequirements = group.TechnicalRequirements,
                EventStartTime = group.EventStartTime,
                EventEndTime = group.EventEndTime,
                ConferenceHallId = group.ConferenceHallId,
                OrganizerGuestId = group.OrganizerGuestId
            });
        }
        public void Update(GroupDto group)
        {
            _groupRepository.Update(new Group()
            {
                Id = group.Id,
                GroupName = group.GroupName,
                NumberOfPeople = group.NumberOfPeople,
                Status = group.Status,
                TechnicalRequirements = group.TechnicalRequirements,
                EventStartTime = group.EventStartTime,
                EventEndTime = group.EventEndTime,
                ConferenceHallId = group.ConferenceHallId,
                OrganizerGuestId = group.OrganizerGuestId
            });
        }
        public void Delete(int groupId)
        {
            _groupRepository.Delete(groupId);
        }
        public void AssignConferenceHall(int groupId, int conferenceHallId)
        {
            _groupRepository.AssignConferenceHall(groupId, conferenceHallId);
        }
        public void UnassignConferenceHall(int groupId)
        {
            _groupRepository.UnassignConferenceHall(groupId);
        }
        public void AssignOrganizerGuest(int groupId, int guestId)
        {
            _groupRepository.AssignOrganizerGuest(groupId, guestId);
        }
        public void UnassignOrganizerGuest(int groupId)
        {
            _groupRepository.UnassignOrganizerGuest(groupId);
        }
    }
}
