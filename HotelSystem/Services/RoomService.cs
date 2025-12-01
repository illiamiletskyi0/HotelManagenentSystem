using Repositories;
using Data.Models;
using Services.DTOs;

namespace Services
{
    public class RoomService
    {
        private readonly RoomRepository _roomRepository = new RoomRepository();

        public RoomService()
        {
        }

        public void Add(RoomDto room)
        {
            _roomRepository.Add(new Room()
            {
                RoomNumber = room.RoomNumber,
                Floor = room.Floor,
                Type = room.Type,
                Description = room.Description,
                MaxGuests = room.MaxGuests,
                Characteristics = room.Characteristics,
                Status = room.Status,
                PricePerDay = room.PricePerDay
            });
        }

        public IEnumerable<RoomDto> GetAll()
        {
            var rooms = _roomRepository.GetAll();
            return rooms.Select(room => new RoomDto()
            {
                Id = room.Id,
                RoomNumber = room.RoomNumber,
                Floor = room.Floor,
                Type = room.Type,
                Description = room.Description,
                MaxGuests = room.MaxGuests,
                Characteristics = room.Characteristics,
                Status = room.Status,
                PricePerDay = room.PricePerDay
            });
        }

        public void Update(RoomDto room)
        {
            _roomRepository.Update(new Room()
            {
                Id = room.Id.Value,
                RoomNumber = room.RoomNumber,
                Floor = room.Floor,
                Type = room.Type,
                Description = room.Description,
                MaxGuests = room.MaxGuests,
                Characteristics = room.Characteristics,
                Status = room.Status,
                PricePerDay = room.PricePerDay
            });
        }
        public void Delete(int id)
        {
            _roomRepository.Delete(id);
        }
    }
}
