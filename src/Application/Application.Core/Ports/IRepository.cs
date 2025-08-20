using Application.Core.Models;
using Application.Shared.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Core.Ports
{
    public interface IRepository
    {
        Task<IEnumerable<ApplicationModel>> GetAll();

        Task CreateAsync(ApplicationModel item, CancellationToken cancellation);
        Task Update(ApplicationModel item);
        Task Delete(string id);
    }
}
