using System;
using System.Collections.Generic;
using System.Text;
using Repositories;
using Services.DTOs;
using Data.Models;

namespace Services
{
    public class ServiceService
    {
        private readonly ServiceRepository _serviceRepository = new ServiceRepository();
        public ServiceService()
        {
        }

        public void Add(ServiceDto service)
        {
            _serviceRepository.Add(new Service()
            {
                Name = service.Name,
                ExecutionTime = service.ExecutionTime,
                Description = service.Description,
                Price = service.Price
            });
        }
        public void Update(ServiceDto service)
        {
            _serviceRepository.Update(new Service()
            {
                Id = service.Id.Value,
                Name = service.Name,
                ExecutionTime = service.ExecutionTime,
                Description = service.Description,
                Price = service.Price
            });
        }
        public IEnumerable<ServiceDto> GetAll()
        {
            var services = _serviceRepository.GetAll();
            return services.Select(service => new ServiceDto()
            {
                Id = service.Id,
                Name = service.Name,
                ExecutionTime = service.ExecutionTime,
                Description = service.Description,
                Price = service.Price
            });
        }
        public void Delete(int id)
        {
            _serviceRepository.Delete(id);
        }
    }
}
