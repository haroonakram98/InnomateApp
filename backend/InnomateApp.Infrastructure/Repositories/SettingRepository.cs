using InnomateApp.Application.Interfaces;
using InnomateApp.Domain.Entities;
using InnomateApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InnomateApp.Infrastructure.Repositories
{
    public class SettingRepository : GenericRepository<Setting>, ISettingRepository
    {
        public SettingRepository(AppDbContext context) : base(context) { }

        public async Task<IReadOnlyList<Setting>> GetSettingsByTenantIdAsync(int tenantId)
        {
            return await _context.Settings
                .IgnoreQueryFilters()
                .Where(s => s.TenantId == tenantId)
                .ToListAsync();
        }
    }
}
