export interface TenantSettings {
  receiptHeader: string;
  receiptFooter: string;
  currencySymbol: string;
  lowStockThreshold: number;
  defaultTaxRate: number;
  enableTax: boolean;
  enableDiscounts: boolean;
  enableFIFO: boolean;
  subscriptionPlan: string;
}
