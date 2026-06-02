import React, { useState, useEffect, ChangeEvent } from 'react';
import { useSettingsStore as usePrintSettingsStore } from '@/store/useSettingsStore.js';
import { useSettingsStore as useServerSettingsStore } from '@/store/settingsStore.js';
import { useAuthStore } from '@/store/useAuthStore.js';
import { useTenantStore } from '@/store/useTenantStore.js';
import { useTheme } from '@/hooks/useTheme.js';
import { useToastStore } from '@/store/useToastStore.js';
import MainLayout from '@/components/layout/MainLayout.js';
import Button from '@/components/ui/Button.js';
import {
  Settings,
  Printer,
  FileText,
  DollarSign,
  Shield,
  Activity,
  Layers,
  Search,
  Users,
  CheckCircle,
  AlertCircle,
  Loader2,
  Info
} from 'lucide-react';

export default function SettingsPage() {
  const { isDark } = useTheme();
  const user = useAuthStore((state) => state.user);
  const isSuperAdmin = user?.tenantId === 1;
  const pushToast = useToastStore((state) => state.push);

  // Local printer / print-agent settings (Zustand client-side persisted store)
  const {
    directPrint,
    useLocalAgent,
    localAgentUrl,
    logoDataUrl,
    toggleDirect,
    toggleLocalAgent,
    setLocalAgentUrl,
    setLogo
  } = usePrintSettingsStore();

  const [printAgentUrl, setPrintAgentUrl] = useState(localAgentUrl);

  // Server-backed settings store
  const {
    settings,
    selectedTenantSettings,
    isLoading: isServerLoading,
    error: serverError,
    fetchSettings,
    saveSettings,
    fetchTenantSettings,
    saveTenantSettings,
    clearSelectedTenantSettings
  } = useServerSettingsStore();

  // Tenant store for Super Admin management
  const { tenants, isLoading: isTenantsLoading, fetchTenants } = useTenantStore();

  // Page local states
  const [activeTab, setActiveTab] = useState<'my-settings' | 'tenant-management'>('my-settings');
  const [selectedTenantId, setSelectedTenantId] = useState<number | ''>('');
  const [tenantSearch, setTenantSearch] = useState('');

  // Setting form values for "My Settings"
  const [myReceiptHeader, setMyReceiptHeader] = useState('');
  const [myReceiptFooter, setMyReceiptFooter] = useState('');
  const [myCurrencySymbol, setMyCurrencySymbol] = useState('');
  const [myLowStockThreshold, setMyLowStockThreshold] = useState(5);
  const [myDefaultTaxRate, setMyDefaultTaxRate] = useState(0);

  // Setting form values for selected tenant (Admin management)
  const [adminReceiptHeader, setAdminReceiptHeader] = useState('');
  const [adminReceiptFooter, setAdminReceiptFooter] = useState('');
  const [adminCurrencySymbol, setAdminCurrencySymbol] = useState('');
  const [adminLowStockThreshold, setAdminLowStockThreshold] = useState(5);
  const [adminDefaultTaxRate, setAdminDefaultTaxRate] = useState(0);
  const [adminEnableTax, setAdminEnableTax] = useState(false);
  const [adminEnableDiscounts, setAdminEnableDiscounts] = useState(true);
  const [adminEnableFIFO, setAdminEnableFIFO] = useState(true);
  const [adminSubscriptionPlan, setAdminSubscriptionPlan] = useState('Basic');

  // Load active tenant settings on mount
  useEffect(() => {
    fetchSettings();
    if (isSuperAdmin) {
      fetchTenants();
    }
  }, [fetchSettings, fetchTenants, isSuperAdmin]);

  // Sync "My Settings" local state from store
  useEffect(() => {
    if (settings) {
      setMyReceiptHeader(settings.receiptHeader);
      setMyReceiptFooter(settings.receiptFooter);
      setMyCurrencySymbol(settings.currencySymbol);
      setMyLowStockThreshold(settings.lowStockThreshold);
      setMyDefaultTaxRate(settings.defaultTaxRate);
    }
  }, [settings]);

  // Sync selected tenant settings state from store when a tenant settings are loaded
  useEffect(() => {
    if (selectedTenantSettings) {
      setAdminReceiptHeader(selectedTenantSettings.receiptHeader);
      setAdminReceiptFooter(selectedTenantSettings.receiptFooter);
      setAdminCurrencySymbol(selectedTenantSettings.currencySymbol);
      setAdminLowStockThreshold(selectedTenantSettings.lowStockThreshold);
      setAdminDefaultTaxRate(selectedTenantSettings.defaultTaxRate);
      setAdminEnableTax(selectedTenantSettings.enableTax);
      setAdminEnableDiscounts(selectedTenantSettings.enableDiscounts);
      setAdminEnableFIFO(selectedTenantSettings.enableFIFO);
      setAdminSubscriptionPlan(selectedTenantSettings.subscriptionPlan);
    }
  }, [selectedTenantSettings]);

  // Sync initial input value for printAgentUrl when store value updates
  useEffect(() => {
    setPrintAgentUrl(localAgentUrl);
  }, [localAgentUrl]);

  // Handle local print agent logo upload
  const onLogoChange = (e: ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (!file) return;

    const reader = new FileReader();
    reader.onload = () => {
      setLogo(reader.result as string);
      pushToast('Receipt logo updated locally', 'success');
    };
    reader.readAsDataURL(file);
  };

  // Save current tenant server-backed settings
  const handleSaveMySettings = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await saveSettings({
        receiptHeader: myReceiptHeader,
        receiptFooter: myReceiptFooter,
        currencySymbol: myCurrencySymbol,
        lowStockThreshold: myLowStockThreshold,
        defaultTaxRate: myDefaultTaxRate,
      });
      pushToast('Settings saved successfully', 'success');
    } catch (err: any) {
      pushToast(err.message || 'Failed to save settings', 'error');
    }
  };

  // Save local printer settings
  const handleSavePrinterSettings = (e: React.FormEvent) => {
    e.preventDefault();
    setLocalAgentUrl(printAgentUrl);
    pushToast('Local print agent URL saved', 'success');
  };

  // Handle tenant select in management tab
  const handleSelectTenant = (tenantId: number) => {
    setSelectedTenantId(tenantId);
    fetchTenantSettings(tenantId);
  };

  // Save settings for selected tenant (Admin)
  const handleSaveTenantSettingsAdmin = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedTenantId) return;

    try {
      await saveTenantSettings(selectedTenantId, {
        receiptHeader: adminReceiptHeader,
        receiptFooter: adminReceiptFooter,
        currencySymbol: adminCurrencySymbol,
        lowStockThreshold: adminLowStockThreshold,
        defaultTaxRate: adminDefaultTaxRate,
        enableTax: adminEnableTax,
        enableDiscounts: adminEnableDiscounts,
        enableFIFO: adminEnableFIFO,
        subscriptionPlan: adminSubscriptionPlan,
      });
      pushToast('Tenant settings updated successfully', 'success');
    } catch (err: any) {
      pushToast(err.message || 'Failed to save tenant settings', 'error');
    }
  };

  // Filters tenants list by search query
  const filteredTenants = tenants.filter((t) =>
    t.name.toLowerCase().includes(tenantSearch.toLowerCase()) ||
    t.code.toLowerCase().includes(tenantSearch.toLowerCase())
  );

  // Styles
  const containerClasses = `min-h-screen p-8 transition-colors duration-300 ${isDark ? 'bg-gray-950 text-white' : 'bg-gray-50/50 text-gray-900'}`;
  const cardClasses = `rounded-3xl border shadow-xl p-6 overflow-hidden transition-colors ${
    isDark ? 'bg-gray-900/50 border-gray-800 backdrop-blur-xl' : 'bg-white border-gray-100 shadow-gray-200/50'
  }`;
  const labelClasses = `block text-sm font-semibold mb-2 ${isDark ? 'text-gray-300' : 'text-gray-700'}`;
  const inputClasses = `w-full px-4 py-3 rounded-2xl border transition-all duration-200 outline-none ${
    isDark
      ? 'bg-gray-950 border-gray-800 text-white focus:ring-4 focus:ring-blue-500/10 focus:border-blue-500'
      : 'bg-white border-gray-200 text-gray-900 focus:ring-4 focus:ring-blue-600/5 focus:border-blue-600'
  }`;
  const toggleBtnClasses = (active: boolean) =>
    `relative inline-flex h-6 w-11 items-center rounded-full transition-colors duration-200 ${
      active ? 'bg-blue-600' : isDark ? 'bg-gray-800' : 'bg-gray-300'
    }`;
  const toggleDotClasses = (active: boolean) =>
    `inline-block h-4 w-4 transform rounded-full bg-white transition-transform duration-200 ${
      active ? 'translate-x-6' : 'translate-x-1'
    }`;

  return (
    <MainLayout>
      <div className={containerClasses}>
        {/* Header Section */}
        <div className="max-w-7xl mx-auto mb-8">
          <div className="flex flex-col md:flex-row md:items-center justify-between gap-6">
            <div>
              <div className="flex items-center gap-3 mb-2">
                <div className="p-2.5 bg-blue-600/10 rounded-2xl text-blue-600">
                  <Settings size={24} />
                </div>
                <h1 className="text-3xl font-bold tracking-tight">Settings</h1>
              </div>
              <p className={isDark ? 'text-gray-400' : 'text-gray-500'}>
                Manage receipt configurations, local printing preferences, default formats, and feature policies.
              </p>
            </div>
          </div>
        </div>

        {/* Tab Selection (Super Admin only) */}
        {isSuperAdmin && (
          <div className="max-w-7xl mx-auto mb-8 flex border-b border-gray-800/20">
            <button
              onClick={() => setActiveTab('my-settings')}
              className={`pb-4 px-6 font-bold text-sm tracking-wide transition-all border-b-2 flex items-center gap-2 ${
                activeTab === 'my-settings'
                  ? 'border-blue-600 text-blue-600'
                  : 'border-transparent text-gray-500 hover:text-gray-300'
              }`}
            >
              <Settings size={18} />
              My Store Settings
            </button>
            <button
              onClick={() => setActiveTab('tenant-management')}
              className={`pb-4 px-6 font-bold text-sm tracking-wide transition-all border-b-2 flex items-center gap-2 ${
                activeTab === 'tenant-management'
                  ? 'border-blue-600 text-blue-600'
                  : 'border-transparent text-gray-500 hover:text-gray-300'
              }`}
            >
              <Users size={18} />
              Global Tenant Management
            </button>
          </div>
        )}

        {/* Content Wrapper */}
        <div className="max-w-7xl mx-auto">
          {activeTab === 'my-settings' ? (
            <div className="grid grid-cols-1 lg:grid-cols-2 gap-8">
              {/* Left Column: Server-Backed Preferences */}
              <div className="space-y-8">
                <div className={cardClasses}>
                  <div className="flex items-center gap-2 mb-6 border-b pb-4 border-gray-800/10">
                    <FileText className="text-blue-500" size={20} />
                    <h2 className="text-xl font-bold">Receipt Layout Customization</h2>
                  </div>
                  
                  <form onSubmit={handleSaveMySettings} className="space-y-6">
                    <div>
                      <label className={labelClasses}>Receipt Header</label>
                      <input
                        type="text"
                        value={myReceiptHeader}
                        onChange={(e) => setMyReceiptHeader(e.target.value)}
                        className={inputClasses}
                        placeholder="e.g., SmartOps Store"
                      />
                    </div>

                    <div>
                      <label className={labelClasses}>Receipt Footer</label>
                      <textarea
                        value={myReceiptFooter}
                        onChange={(e) => setMyReceiptFooter(e.target.value)}
                        rows={3}
                        className={inputClasses}
                        placeholder="e.g., Thank you for shopping with us!"
                      />
                    </div>

                    <div className="grid grid-cols-1 sm:grid-cols-3 gap-4 pt-2">
                      <div>
                        <label className={labelClasses}>Currency Symbol</label>
                        <input
                          type="text"
                          value={myCurrencySymbol}
                          onChange={(e) => setMyCurrencySymbol(e.target.value)}
                          className={inputClasses}
                          placeholder="e.g., Rs."
                        />
                      </div>
                      <div>
                        <label className={labelClasses}>Low Stock Threshold</label>
                        <input
                          type="number"
                          value={myLowStockThreshold}
                          onChange={(e) => setMyLowStockThreshold(Number(e.target.value))}
                          className={inputClasses}
                          min={0}
                        />
                      </div>
                      <div>
                        <label className={labelClasses}>Default Tax Rate (%)</label>
                        <input
                          type="number"
                          value={myDefaultTaxRate}
                          onChange={(e) => setMyDefaultTaxRate(Number(e.target.value))}
                          className={inputClasses}
                          min={0}
                          max={100}
                          step="0.01"
                        />
                      </div>
                    </div>

                    <div className="flex justify-end pt-4">
                      <Button type="submit" disabled={isServerLoading}>
                        {isServerLoading ? (
                          <>
                            <Loader2 size={16} className="animate-spin mr-2 inline" />
                            Saving...
                          </>
                        ) : (
                          'Save Store Settings'
                        )}
                      </Button>
                    </div>
                  </form>
                </div>

                {/* Tenant Policy Indicators */}
                <div className={cardClasses}>
                  <div className="flex items-center gap-2 mb-6 border-b pb-4 border-gray-800/10">
                    <Shield className="text-purple-500" size={20} />
                    <h2 className="text-xl font-bold">Enabled Features & Plan Policy</h2>
                  </div>

                  {!isSuperAdmin && (
                    <div className="mb-6 p-4 rounded-2xl bg-amber-500/10 border border-amber-500/20 text-amber-500 text-sm flex items-start gap-3">
                      <Info size={20} className="shrink-0 mt-0.5" />
                      <div>
                        <span className="font-bold">Feature policies are managed globally.</span>
                        <p className="mt-1 text-xs opacity-90">
                          If you need to change your subscription plan or toggle special feature keys (FIFO inventory, tax rules, etc.), please contact the main administrator.
                        </p>
                      </div>
                    </div>
                  )}

                  <div className="space-y-6">
                    <div className="flex items-center justify-between p-3.5 bg-gray-500/5 rounded-2xl">
                      <div>
                        <div className="font-bold text-sm">Subscription Tier</div>
                        <div className="text-xs text-gray-500 mt-0.5">Determines available modules & storage</div>
                      </div>
                      <span className="px-3.5 py-1.5 rounded-full bg-blue-600/10 border border-blue-600/20 text-blue-500 text-xs font-black uppercase tracking-wider">
                        {settings?.subscriptionPlan || 'Basic'}
                      </span>
                    </div>

                    <div className="flex items-center justify-between">
                      <div>
                        <div className="font-bold text-sm">FIFO Stock Inventory Engine</div>
                        <div className="text-xs text-gray-500 mt-0.5">Calculates batch costs sequentially</div>
                      </div>
                      <span
                        className={`px-3 py-1 rounded-full text-xs font-bold ${
                          settings?.enableFIFO
                            ? 'bg-green-500/10 text-green-500 border border-green-500/20'
                            : 'bg-gray-500/10 text-gray-500 border border-gray-500/20'
                        }`}
                      >
                        {settings?.enableFIFO ? 'ON' : 'OFF'}
                      </span>
                    </div>

                    <div className="flex items-center justify-between">
                      <div>
                        <div className="font-bold text-sm">Tax Computation Mode</div>
                        <div className="text-xs text-gray-500 mt-0.5">Enables tax rules during checkouts</div>
                      </div>
                      <span
                        className={`px-3 py-1 rounded-full text-xs font-bold ${
                          settings?.enableTax
                            ? 'bg-green-500/10 text-green-500 border border-green-500/20'
                            : 'bg-gray-500/10 text-gray-500 border border-gray-500/20'
                        }`}
                      >
                        {settings?.enableTax ? 'ON' : 'OFF'}
                      </span>
                    </div>

                    <div className="flex items-center justify-between">
                      <div>
                        <div className="font-bold text-sm">Allow Sales Discounts</div>
                        <div className="text-xs text-gray-500 mt-0.5">Allows cashier item & total markdown</div>
                      </div>
                      <span
                        className={`px-3 py-1 rounded-full text-xs font-bold ${
                          settings?.enableDiscounts
                            ? 'bg-green-500/10 text-green-500 border border-green-500/20'
                            : 'bg-gray-500/10 text-gray-500 border border-gray-500/20'
                        }`}
                      >
                        {settings?.enableDiscounts ? 'ON' : 'OFF'}
                      </span>
                    </div>
                  </div>
                </div>
              </div>

              {/* Right Column: Local Printer Preference */}
              <div className="space-y-8">
                <div className={cardClasses}>
                  <div className="flex items-center gap-2 mb-6 border-b pb-4 border-gray-800/10">
                    <Printer className="text-green-500" size={20} />
                    <h2 className="text-xl font-bold">Local Printer Configuration</h2>
                  </div>

                  <form onSubmit={handleSavePrinterSettings} className="space-y-6">
                    <div className="space-y-4">
                      {/* Direct Print Toggle */}
                      <div className="flex items-center justify-between">
                        <div>
                          <p className="font-bold text-sm">Direct WebUSB Printing</p>
                          <p className="text-xs text-gray-500">Prints directly using browser WebUSB features</p>
                        </div>
                        <button
                          type="button"
                          onClick={() => toggleDirect()}
                          className={toggleBtnClasses(directPrint)}
                        >
                          <span className={toggleDotClasses(directPrint)} />
                        </button>
                      </div>

                      {/* Local Agent Toggle */}
                      <div className="flex items-center justify-between">
                        <div>
                          <p className="font-bold text-sm">Local Print Agent Proxy</p>
                          <p className="text-xs text-gray-500">Routes prints via local agent service (Epson L1800)</p>
                        </div>
                        <button
                          type="button"
                          onClick={() => toggleLocalAgent()}
                          className={toggleBtnClasses(useLocalAgent)}
                        >
                          <span className={toggleDotClasses(useLocalAgent)} />
                        </button>
                      </div>
                    </div>

                    {/* Printer Agent URL input */}
                    <div className="pt-2">
                      <label className={labelClasses}>Local Print Agent URL</label>
                      <div className="flex gap-3">
                        <input
                          type="text"
                          className={inputClasses}
                          value={printAgentUrl}
                          onChange={(e) => setPrintAgentUrl(e.target.value)}
                          placeholder="http://localhost:3800/print"
                        />
                        <Button type="submit">Save URL</Button>
                      </div>
                    </div>

                    {/* Logo upload (for receipts) */}
                    <div className="pt-4 border-t border-gray-800/10">
                      <label className={labelClasses}>Upload Logo (used for receipts)</label>
                      <input
                        type="file"
                        accept="image/*"
                        onChange={onLogoChange}
                        className="w-full text-sm text-gray-400 file:mr-4 file:py-2.5 file:px-4 file:rounded-xl file:border-0 file:text-xs file:font-semibold file:bg-blue-600/10 file:text-blue-500 hover:file:bg-blue-600/20 file:cursor-pointer"
                      />
                      
                      {logoDataUrl && (
                        <div className="mt-4 p-4 rounded-2xl bg-gray-500/5 flex items-center justify-center border border-dashed border-gray-800/20">
                          <div className="text-center">
                            <img
                              src={logoDataUrl}
                              alt="Store logo preview"
                              className="max-h-24 object-contain rounded border border-gray-800/20 mx-auto"
                            />
                            <button
                              type="button"
                              onClick={() => {
                                setLogo(undefined);
                                pushToast('Logo removed', 'success');
                              }}
                              className="mt-2 text-xs text-red-500 hover:underline"
                            >
                              Remove Logo
                            </button>
                          </div>
                        </div>
                      )}
                    </div>
                  </form>
                </div>
              </div>
            </div>
          ) : (
            /* Super Admin Tenant Settings Management */
            <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
              {/* Tenant Selection List */}
              <div className="lg:col-span-1 space-y-6">
                <div className={cardClasses}>
                  <div className="flex items-center gap-2 mb-6 border-b pb-4 border-gray-800/10">
                    <Users className="text-blue-500" size={20} />
                    <h2 className="text-xl font-bold font-sans">Tenants List</h2>
                  </div>

                  {/* Search Input */}
                  <div className="relative mb-6">
                    <Search className="absolute left-4 top-1/2 -translate-y-1/2 text-gray-500" size={18} />
                    <input
                      type="text"
                      placeholder="Search tenants..."
                      value={tenantSearch}
                      onChange={(e) => setTenantSearch(e.target.value)}
                      className="w-full pl-11 pr-4 py-3 rounded-2xl border bg-gray-950 border-gray-800 text-white outline-none focus:border-blue-500 transition"
                    />
                  </div>

                  {/* List */}
                  <div className="space-y-2 max-h-[450px] overflow-y-auto pr-1">
                    {isTenantsLoading ? (
                      <div className="py-12 text-center text-gray-500">
                        <Loader2 className="animate-spin inline mr-2" />
                        Loading tenants...
                      </div>
                    ) : filteredTenants.length === 0 ? (
                      <div className="py-12 text-center text-gray-500">
                        No tenants match your search.
                      </div>
                    ) : (
                      filteredTenants.map((t) => (
                        <button
                          key={t.tenantId}
                          onClick={() => handleSelectTenant(t.tenantId)}
                          className={`w-full text-left p-4 rounded-2xl border transition-all duration-200 flex items-center justify-between ${
                            selectedTenantId === t.tenantId
                              ? 'border-blue-600 bg-blue-600/10 shadow-lg shadow-blue-600/5'
                              : isDark
                              ? 'border-gray-800 bg-gray-950 hover:bg-gray-900'
                              : 'border-gray-200 bg-gray-50 hover:bg-gray-100'
                          }`}
                        >
                          <div>
                            <div className="font-bold text-sm">{t.name}</div>
                            <div className="text-xs text-gray-500 mt-1">Code: {t.code}</div>
                          </div>
                          <div className="text-xs px-2.5 py-1.5 rounded-xl bg-gray-500/10 border border-gray-800/20 text-gray-400 uppercase tracking-wider font-extrabold">
                            ID {t.tenantId}
                          </div>
                        </button>
                      ))
                    )}
                  </div>
                </div>
              </div>

              {/* Settings Configuration Panel */}
              <div className="lg:col-span-2 space-y-6">
                {selectedTenantId ? (
                  <div className={cardClasses}>
                    <div className="flex items-center justify-between mb-6 border-b pb-4 border-gray-800/10">
                      <div className="flex items-center gap-2">
                        <Settings className="text-blue-500" size={20} />
                        <h2 className="text-xl font-bold">
                          Configure {tenants.find((t) => t.tenantId === selectedTenantId)?.name} Settings
                        </h2>
                      </div>
                      <button
                        onClick={() => {
                          setSelectedTenantId('');
                          clearSelectedTenantSettings();
                        }}
                        className="text-xs text-gray-500 hover:text-white hover:underline"
                      >
                        Deselect
                      </button>
                    </div>

                    {isServerLoading ? (
                      <div className="py-24 text-center">
                        <Loader2 size={32} className="animate-spin inline mr-2 text-blue-500" />
                        <p className="text-sm mt-3 text-gray-500">Retrieving tenant configuration...</p>
                      </div>
                    ) : (
                      <form onSubmit={handleSaveTenantSettingsAdmin} className="space-y-8">
                        {/* Section 1: Standard Tenant Config */}
                        <div className="space-y-4">
                          <h3 className="text-sm uppercase tracking-wider font-extrabold text-blue-500">
                            Receipt & General Formatting
                          </h3>
                          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                            <div>
                              <label className={labelClasses}>Receipt Header</label>
                              <input
                                type="text"
                                value={adminReceiptHeader}
                                onChange={(e) => setAdminReceiptHeader(e.target.value)}
                                className={inputClasses}
                                placeholder="Store Header"
                              />
                            </div>
                            <div>
                              <label className={labelClasses}>Currency Symbol</label>
                              <input
                                type="text"
                                value={adminCurrencySymbol}
                                onChange={(e) => setAdminCurrencySymbol(e.target.value)}
                                className={inputClasses}
                                placeholder="Currency"
                              />
                            </div>
                          </div>
                          
                          <div>
                            <label className={labelClasses}>Receipt Footer</label>
                            <textarea
                              value={adminReceiptFooter}
                              onChange={(e) => setAdminReceiptFooter(e.target.value)}
                              rows={2}
                              className={inputClasses}
                              placeholder="Store Footer Note"
                            />
                          </div>

                          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                            <div>
                              <label className={labelClasses}>Low Stock Threshold</label>
                              <input
                                type="number"
                                value={adminLowStockThreshold}
                                onChange={(e) => setAdminLowStockThreshold(Number(e.target.value))}
                                className={inputClasses}
                                min={0}
                              />
                            </div>
                            <div>
                              <label className={labelClasses}>Default Tax Rate (%)</label>
                              <input
                                type="number"
                                value={adminDefaultTaxRate}
                                onChange={(e) => setAdminDefaultTaxRate(Number(e.target.value))}
                                className={inputClasses}
                                min={0}
                                max={100}
                                step="0.01"
                              />
                            </div>
                          </div>
                        </div>

                        {/* Section 2: Policy & Feature Flags */}
                        <div className="space-y-6 pt-4 border-t border-gray-800/10">
                          <h3 className="text-sm uppercase tracking-wider font-extrabold text-purple-500">
                            Feature Entitlements & Toggles
                          </h3>

                          {/* Subscription Select */}
                          <div>
                            <label className={labelClasses}>Subscription Tier</label>
                            <select
                              value={adminSubscriptionPlan}
                              onChange={(e) => setAdminSubscriptionPlan(e.target.value)}
                              className={inputClasses}
                            >
                              <option value="Basic">Basic Plan</option>
                              <option value="Premium">Premium Plan</option>
                              <option value="Enterprise">Enterprise Plan</option>
                            </select>
                          </div>

                          {/* Toggles */}
                          <div className="space-y-4 bg-gray-500/5 p-4 rounded-2xl">
                            {/* FIFO Inventory Toggle */}
                            <div className="flex items-center justify-between">
                              <div>
                                <p className="font-bold text-sm">FIFO Stock Inventory Engine</p>
                                <p className="text-xs text-gray-500">Enforces cost allocations in purchase sequence</p>
                              </div>
                              <button
                                type="button"
                                onClick={() => setAdminEnableFIFO(!adminEnableFIFO)}
                                className={toggleBtnClasses(adminEnableFIFO)}
                              >
                                <span className={toggleDotClasses(adminEnableFIFO)} />
                              </button>
                            </div>

                            {/* Tax Computations Toggle */}
                            <div className="flex items-center justify-between">
                              <div>
                                <p className="font-bold text-sm">Tax Computations Mode</p>
                                <p className="text-xs text-gray-500">Enables sales & invoice VAT/GST math</p>
                              </div>
                              <button
                                type="button"
                                onClick={() => setAdminEnableTax(!adminEnableTax)}
                                className={toggleBtnClasses(adminEnableTax)}
                              >
                                <span className={toggleDotClasses(adminEnableTax)} />
                              </button>
                            </div>

                            {/* Sale Discounts Toggle */}
                            <div className="flex items-center justify-between">
                              <div>
                                <p className="font-bold text-sm">Allow Sales Discounts</p>
                                <p className="text-xs text-gray-500">Enables front-end and backend cash discounts</p>
                              </div>
                              <button
                                type="button"
                                onClick={() => setAdminEnableDiscounts(!adminEnableDiscounts)}
                                className={toggleBtnClasses(adminEnableDiscounts)}
                              >
                                <span className={toggleDotClasses(adminEnableDiscounts)} />
                              </button>
                            </div>
                          </div>
                        </div>

                        <div className="flex justify-end pt-4">
                          <Button type="submit" disabled={isServerLoading}>
                            {isServerLoading ? (
                              <>
                                <Loader2 size={16} className="animate-spin mr-2 inline" />
                                Saving...
                              </>
                            ) : (
                              'Apply Tenant Configuration'
                            )}
                          </Button>
                        </div>
                      </form>
                    )}
                  </div>
                ) : (
                  <div className="rounded-3xl border border-dashed border-gray-800/30 p-12 text-center text-gray-500 h-[300px] flex flex-col justify-center items-center">
                    <Users size={48} className="text-gray-600 mb-4" />
                    <h3 className="font-bold text-lg">No Tenant Selected</h3>
                    <p className="text-sm mt-1 max-w-sm">
                      Choose a tenant from the side panel list to view and configure their global feature entitlements, settings keys, and subscription tier.
                    </p>
                  </div>
                )}
              </div>
            </div>
          )}
        </div>
      </div>
    </MainLayout>
  );
}