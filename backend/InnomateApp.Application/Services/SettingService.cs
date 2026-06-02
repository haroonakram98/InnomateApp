using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InnomateApp.Application.Interfaces;
using InnomateApp.Domain.Entities;

namespace InnomateApp.Application.Services
{
    public class SettingService : ISettingService
    {
        private readonly IUnitOfWork _uow;
        private readonly ITenantProvider _tenantProvider;

        private static readonly Dictionary<string, string> DefaultSettings = new()
        {
            { "ReceiptHeader", "SmartOps Store" },
            { "ReceiptFooter", "Thank you for shopping with us!" },
            { "CurrencySymbol", "Rs." },
            { "LowStockThreshold", "5" },
            { "DefaultTaxRate", "0" },
            { "Feature_EnableTax", "false" },
            { "Feature_EnableDiscounts", "true" },
            { "Feature_EnableFIFO", "true" },
            { "SubscriptionPlan", "Basic" }
        };

        public SettingService(IUnitOfWork uow, ITenantProvider tenantProvider)
        {
            _uow = uow;
            _tenantProvider = tenantProvider;
        }

        public async Task<Dictionary<string, string>> GetSettingsAsync()
        {
            // Returns current tenant's settings (automatically filtered by EF global filters)
            var dbSettings = await _uow.Settings.GetAllAsync();
            var settingsDict = dbSettings.ToDictionary(s => s.Key, s => s.Value);

            // Merge with defaults
            foreach (var defaultValue in DefaultSettings)
            {
                if (!settingsDict.ContainsKey(defaultValue.Key))
                {
                    settingsDict[defaultValue.Key] = defaultValue.Value;
                }
            }

            return settingsDict;
        }

        public async Task SaveSettingsAsync(Dictionary<string, string> settings)
        {
            var dbSettings = await _uow.Settings.GetAllAsync();
            var dbSettingsDict = dbSettings.ToDictionary(s => s.Key, s => s);

            foreach (var kvp in settings)
            {
                // Protect read-only system settings from being updated by normal tenants
                if (IsSystemOnlySetting(kvp.Key))
                {
                    continue;
                }

                if (dbSettingsDict.TryGetValue(kvp.Key, out var setting))
                {
                    setting.Value = kvp.Value ?? string.Empty;
                    await _uow.Settings.UpdateAsync(setting);
                }
                else
                {
                    var newSetting = new Setting
                    {
                        Key = kvp.Key,
                        Value = kvp.Value ?? string.Empty
                    };
                    await _uow.Settings.AddAsync(newSetting);
                }
            }

            await _uow.SaveChangesAsync();
        }

        public async Task<Dictionary<string, string>> GetTenantSettingsAsync(int tenantId)
        {
            var currentTenantId = _tenantProvider.GetTenantId();
            if (currentTenantId != 1)
            {
                throw new UnauthorizedAccessException("Only the main tenant can access settings of other tenants.");
            }

            var dbSettings = await _uow.Settings.GetSettingsByTenantIdAsync(tenantId);
            var settingsDict = dbSettings.ToDictionary(s => s.Key, s => s.Value);

            // Merge with defaults
            foreach (var defaultValue in DefaultSettings)
            {
                if (!settingsDict.ContainsKey(defaultValue.Key))
                {
                    settingsDict[defaultValue.Key] = defaultValue.Value;
                }
            }

            return settingsDict;
        }

        public async Task SaveTenantSettingsAsync(int tenantId, Dictionary<string, string> settings)
        {
            var currentTenantId = _tenantProvider.GetTenantId();
            if (currentTenantId != 1)
            {
                throw new UnauthorizedAccessException("Only the main tenant can save settings of other tenants.");
            }

            var dbSettings = await _uow.Settings.GetSettingsByTenantIdAsync(tenantId);
            var dbSettingsDict = dbSettings.ToDictionary(s => s.Key, s => s);

            foreach (var kvp in settings)
            {
                if (dbSettingsDict.TryGetValue(kvp.Key, out var setting))
                {
                    setting.Value = kvp.Value ?? string.Empty;
                    await _uow.Settings.UpdateAsync(setting);
                }
                else
                {
                    var newSetting = new Setting
                    {
                        Key = kvp.Key,
                        Value = kvp.Value ?? string.Empty
                    };
                    newSetting.SetTenantId(tenantId);
                    await _uow.Settings.AddAsync(newSetting);
                }
            }

            await _uow.SaveChangesAsync();
        }

        private bool IsSystemOnlySetting(string key)
        {
            return key.StartsWith("Feature_") || key == "SubscriptionPlan";
        }
    }
}
