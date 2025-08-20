using Application.Shared.Dto;
using System.Collections.Concurrent;
using System.Collections.Generic;


namespace Application.Infrastructure.CacheService
{
    public class ApplicationCache 
    {
        private static readonly ConcurrentDictionary<string, string> _eventDictionary = new();

        private static readonly ConcurrentDictionary<long, (string FirstName, string MiddleName, string LastName)> _userDictionary = new();


        public static void UpdateEventCache(ApplicationEventCacheDto dto)
        {
            _eventDictionary.AddOrUpdate(
                dto.EventId,
                dto.EventTitle,
                (key, title) => dto.EventTitle
            );
                
        }

        public static void UpdateUserCache(ApplicationUserCacheDto dto)
        {
            _userDictionary.AddOrUpdate(
               dto.UserId,
               (dto.FirstName, dto.MiddleName, dto.LastName),
               (key, existValue) => (dto.FirstName, dto.MiddleName, dto.LastName)
            );

        }

        public static ConcurrentDictionary<string, string> GetEventData()
        {
            return _eventDictionary;
        }
        
        public static ConcurrentDictionary<long, (string FirstName, string MiddleName, string LastName)> GetUserData()
        {
            return _userDictionary;
        }

        public static async Task WaitForDataAsync(CancellationToken cancellationToken)
        {
            while (!_eventDictionary.Any() && !_userDictionary.Any())
            {
                await Task.Delay(600, cancellationToken);
                Console.WriteLine("Ожидание данных...");
            }
        }

    }
}
