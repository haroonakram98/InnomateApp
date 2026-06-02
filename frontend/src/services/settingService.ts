import api from '@/lib/utils/axios.js';
import { TenantSettings } from '../types/setting.js';

const mapToSettings = (raw: Record<string, string>): TenantSettings => ({
  receiptHeader: raw['ReceiptHeader'] || '',
  receiptFooter: raw['ReceiptFooter'] || '',
  currencySymbol: raw['CurrencySymbol'] || '',
  lowStockThreshold: Number(raw['LowStockThreshold'] || 0),
  defaultTaxRate: Number(raw['DefaultTaxRate'] || 0),
  enableTax: raw['Feature_EnableTax'] === 'true',
  enableDiscounts: raw['Feature_EnableDiscounts'] === 'true',
  enableFIFO: raw['Feature_EnableFIFO'] === 'true',
  subscriptionPlan: raw['SubscriptionPlan'] || 'Basic',
});

const mapToRaw = (settings: Partial<TenantSettings>): Record<string, string> => {
  const raw: Record<string, string> = {};
  if (settings.receiptHeader !== undefined) raw['ReceiptHeader'] = settings.receiptHeader;
  if (settings.receiptFooter !== undefined) raw['ReceiptFooter'] = settings.receiptFooter;
  if (settings.currencySymbol !== undefined) raw['CurrencySymbol'] = settings.currencySymbol;
  if (settings.lowStockThreshold !== undefined) raw['LowStockThreshold'] = String(settings.lowStockThreshold);
  if (settings.defaultTaxRate !== undefined) raw['DefaultTaxRate'] = String(settings.defaultTaxRate);
  if (settings.enableTax !== undefined) raw['Feature_EnableTax'] = String(settings.enableTax);
  if (settings.enableDiscounts !== undefined) raw['Feature_EnableDiscounts'] = String(settings.enableDiscounts);
  if (settings.enableFIFO !== undefined) raw['Feature_EnableFIFO'] = String(settings.enableFIFO);
  if (settings.subscriptionPlan !== undefined) raw['SubscriptionPlan'] = settings.subscriptionPlan;
  return raw;
};

export const settingService = {
  getSettings: async (): Promise<TenantSettings> => {
    const response = await api.get('/settings');
    return mapToSettings(response.data);
  },

  saveSettings: async (settings: Partial<TenantSettings>): Promise<void> => {
    const payload = mapToRaw(settings);
    await api.post('/settings', payload);
  },

  getTenantSettings: async (tenantId: number): Promise<TenantSettings> => {
    const response = await api.get(`/settings/tenant/${tenantId}`);
    return mapToSettings(response.data);
  },

  saveTenantSettings: async (tenantId: number, settings: Partial<TenantSettings>): Promise<void> => {
    const payload = mapToRaw(settings);
    await api.post(`/settings/tenant/${tenantId}`, payload);
  },
};
