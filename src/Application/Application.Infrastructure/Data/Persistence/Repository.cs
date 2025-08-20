using Application.Core.Models;
using Application.Core.Ports;
using Application.Shared.Dto;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Infrastructure.Data.Persistence
{
    public class Repository : IRepository
    {
        private readonly DapperContext _context;

        public Repository(DapperContext  context)
        {
            _context = context ?? throw new ArgumentException(nameof(context));
        }

        public async Task<IEnumerable<ApplicationModel>> GetAll()
        {
            var query = "SELECT * FROM Application ORDER BY Id";

            using var connection = _context.CreateConnection();

            return await connection.QueryAsync<ApplicationModel>(query);
        }

        public async Task CreateAsync(ApplicationModel item, CancellationToken cancellation)
        {
            var query = "INSERT INTO Application (id, user_id, event_id, status) VALUES (@id, @UserId, @EventId, @Status) RETURNING Id";

            using var connection = _context.CreateConnection();

            await connection.ExecuteAsync(query, new
            {
                item.Id,
                item.UserId,
                item.EventId,
                item.Status
            });
        }

        public Task Update(ApplicationModel item)
        {
            throw new NotImplementedException();
        }

        public async Task Delete(string id)
        {
            var query = "DELETE FROM Application WHERE id = @Id";
            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(query, new
            {
                Id = id
            });
        }

    }
}
