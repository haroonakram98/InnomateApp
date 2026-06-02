using System.Collections.Generic;
using System.Threading.Tasks;

namespace InnomateApp.Application.Interfaces
{
    public interface ISettingService
    {
        Task<Dictionary<string, string>> GetSettingsAsync();
        Task SaveSettingsAsync(Dictionary<string, string> settings);
        Task<Dictionary<string, string>> GetTenantSettingsAsync(int tenantId);
        Task SaveTenantSettingsAsync(int tenantId, Dictionary<string, string> settings);
    }
}
