using Application.Core.Ports;
using Application.Infrastructure.CacheService;
using Application.Infrastructure.Messaging.Producer;
using Application.Service.Commands;
using Application.Shared.Dto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service.Services
{
    public class ApplicationService : IService
    {
        private readonly IRepository _repository;
        private readonly ApplicationProducer _producer;

        public ApplicationService(ApplicationProducer producer, IRepository repository)
        {
            _producer = producer;
            _repository = repository;
        }

        public async Task<List<GetApplicationDto>> GetForApplicationData(CancellationToken cancellation)
        {
            var application = await _repository.GetAll();

            await _producer.ProduceApplicationData();

            var eventCacheData = ApplicationCache.GetEventData();

            var userCacheData = ApplicationCache.GetUserData();

            var applicationDto = application.Select(a =>
            {
                var eventTitle = eventCacheData.ContainsKey(a.EventId)
                    ? eventCacheData[a.EventId]
                    : null;

                var userData = userCacheData.ContainsKey(a.UserId)
                    ? userCacheData[a.UserId]
                    : (null, null, null);

                return new GetApplicationDto
                {
                    FirstName = userData.Item1,
                    MiddleName = userData.Item2,
                    LastName = userData.Item3,
                    EventTitle = eventTitle,
                    status = a.Status,
                    CreatedAt = a.CreatedAt,
                    UpdatedAt = a.UpdatedAt
                };
            }).ToList();

            return applicationDto;

        }
    }
}
