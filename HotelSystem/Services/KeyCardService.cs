using Data.Models;
using Repositories;
using Services.DTOs;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace Services
{
    public class KeyCardService
    {
        private readonly KeyCardRepository _keyCardRepository = new KeyCardRepository();
        public KeyCardService()
        {
        }

        public void Add(KeyCardDto keyCard)
        {
            _keyCardRepository.Add(new KeyCard()
            {
                CardCode = keyCard.CardCode,
                Status = keyCard.Status,
                RoomId = keyCard.RoomId,
                ActivationDate = keyCard.ActivationDate,
                ExpiryDate = keyCard.ExpiryDate,
                GuestId = keyCard.GuestId
            });
        }

        public IEnumerable<KeyCardDto> GetAll()
        {
            var keyCards = _keyCardRepository.GetAll();
            return keyCards.Select(keyCard => new KeyCardDto()
            {
                Id = keyCard.Id,
                CardCode = keyCard.CardCode,
                Status = keyCard.Status,
                RoomId = keyCard.RoomId,
                GuestId = keyCard.GuestId,
                ActivationDate = keyCard.ActivationDate,
                ExpiryDate = keyCard.ExpiryDate
            });
        }

        public void Update(KeyCardDto keyCard)
        {
            _keyCardRepository.Update(new KeyCard()
            {
                Id = keyCard.Id.Value,
                CardCode = keyCard.CardCode,
                Status = keyCard.Status,
                RoomId = keyCard.RoomId,
                ActivationDate = keyCard.ActivationDate,
                ExpiryDate = keyCard.ExpiryDate,
                GuestId = keyCard.GuestId
            });
        }

        public void Delete(int id)
        {
            _keyCardRepository.Delete(id);
        }

        public void AssignGuest(int keyCardId, int guestId)
        {
            _keyCardRepository.AssignGuest(keyCardId, guestId);
        }

        public void UnassignGuest(int keyCardId)
        {
            _keyCardRepository.UnassignGuest(keyCardId);
        }
    }
}
