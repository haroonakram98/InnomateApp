import { create } from 'zustand';
import { persist } from 'zustand/middleware';
import { TenantSettings } from '../types/setting.js';
import { settingService } from '../services/settingService.js';

interface SettingsState {
  theme: 'dark' | 'light';
  toggleTheme: () => void;
  
  // Server-backed settings
  settings: TenantSettings | null;
  selectedTenantSettings: TenantSettings | null;
  isLoading: boolean;
  error: string | null;
  
  fetchSettings: () => Promise<void>;
  saveSettings: (settings: Partial<TenantSettings>) => Promise<void>;
  fetchTenantSettings: (tenantId: number) => Promise<void>;
  saveTenantSettings: (tenantId: number, settings: Partial<TenantSettings>) => Promise<void>;
  clearSelectedTenantSettings: () => void;
}

export const useSettingsStore = create<SettingsState>()(
  persist(
    (set, get) => ({
      theme: 'dark',
      toggleTheme: () =>
        set((state) => ({
          theme: state.theme === 'dark' ? 'light' : 'dark',
        })),

      settings: null,
      selectedTenantSettings: null,
      isLoading: false,
      error: null,

      fetchSettings: async () => {
        set({ isLoading: true, error: null });
        try {
          const settings = await settingService.getSettings();
          set({ settings, isLoading: false });
        } catch (err: any) {
          set({ error: err.response?.data?.message || 'Failed to fetch settings', isLoading: false });
        }
      },

      saveSettings: async (newSettings) => {
        set({ isLoading: true, error: null });
        try {
          await settingService.saveSettings(newSettings);
          // Refresh settings after saving
          const settings = await settingService.getSettings();
          set({ settings, isLoading: false });
        } catch (err: any) {
          set({ error: err.response?.data?.message || 'Failed to save settings', isLoading: false });
          throw err;
        }
      },

      fetchTenantSettings: async (tenantId) => {
        set({ isLoading: true, error: null });
        try {
          const selectedTenantSettings = await settingService.getTenantSettings(tenantId);
          set({ selectedTenantSettings, isLoading: false });
        } catch (err: any) {
          set({ error: err.response?.data?.message || `Failed to fetch settings for tenant ${tenantId}`, isLoading: false });
        }
      },

      saveTenantSettings: async (tenantId, tenantSettings) => {
        set({ isLoading: true, error: null });
        try {
          await settingService.saveTenantSettings(tenantId, tenantSettings);
          const selectedTenantSettings = await settingService.getTenantSettings(tenantId);
          set({ selectedTenantSettings, isLoading: false });
        } catch (err: any) {
          set({ error: err.response?.data?.message || `Failed to save settings for tenant ${tenantId}`, isLoading: false });
          throw err;
        }
      },

      clearSelectedTenantSettings: () => set({ selectedTenantSettings: null }),
    }),
    {
      name: 'settings-storage',
      partialize: (state) => ({ theme: state.theme }), // Only persist theme in localStorage
    }
  )
);
