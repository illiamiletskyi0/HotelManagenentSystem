using Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using Services.DTOs;
using Data.Models;

namespace Services
{
    public class PaymentService
    {
        private readonly PaymentRepository _paymentRepository = new PaymentRepository();
        public PaymentService() 
        { 
        }

        public void Add(PaymentDto payment)
        {
            _paymentRepository.Add(new Payment()
            {
                OperationType = payment.OperationType,
                Amount = payment.Amount,
                PaymentMethod = payment.PaymentMethod,
                Currency = payment.Currency,
                TransactionStatus = payment.TransactionStatus,
                TransactionTime = payment.TransactionTime,
                ReservationId = payment.ReservationId,
                GuestId = payment.GuestId
            });
        }
        public void Update(PaymentDto payment)
        {
            _paymentRepository.Update(new Payment()
            {
                Id = payment.Id.Value,
                OperationType = payment.OperationType,
                Amount = payment.Amount,
                PaymentMethod = payment.PaymentMethod,
                Currency = payment.Currency,
                TransactionStatus = payment.TransactionStatus,
                TransactionTime = payment.TransactionTime,
                ReservationId = payment.ReservationId,
                GuestId = payment.GuestId
            });
        }
        public void Delete(PaymentDto payment)
        {
            _paymentRepository.Delete(payment.Id.Value);
        }

        public IEnumerable<PaymentDto> GetAll()
        {
            var payments = _paymentRepository.GetAll();
            return payments.Select(payment => new PaymentDto()
            {
                Id = payment.Id,
                OperationType = payment.OperationType,
                Amount = payment.Amount,
                PaymentMethod = payment.PaymentMethod,
                Currency = payment.Currency,
                TransactionStatus = payment.TransactionStatus,
                TransactionTime = payment.TransactionTime,
                ReservationId = payment.ReservationId,
                GuestId = payment.GuestId
            });
        }
    }
}
