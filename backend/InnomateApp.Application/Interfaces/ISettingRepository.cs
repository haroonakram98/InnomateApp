using InnomateApp.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InnomateApp.Application.Interfaces
{
    public interface ISettingRepository : IGenericRepository<Setting>
    {
        Task<IReadOnlyList<Setting>> GetSettingsByTenantIdAsync(int tenantId);
    }
}
