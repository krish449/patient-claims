export interface Provider {
  id: string;
  firstName: string;
  lastName: string;
  fullName: string;
  credentials?: string;
  npi: string;
  specialty?: string;
  taxId?: string;
  providerType?: string;
  phone?: string;
  fax?: string;
  email?: string;
  addressLine1?: string;
  city?: string;
  state?: string;
  zipCode?: string;
  licenseNumber?: string;
  licenseState?: string;
  isActive: boolean;
  createdAt: string;
  createdBy: string;
  updatedAt?: string;
  updatedBy?: string;
}

export interface ProviderListItem {
  id: string;
  fullName: string;
  credentials?: string;
  npi: string;
  specialty?: string;
  providerType?: string;
  phone?: string;
  isActive: boolean;
}

export interface CreateProvider {
  firstName: string;
  lastName: string;
  credentials?: string;
  npi: string;
  specialty?: string;
  taxId?: string;
  providerType?: string;
  phone?: string;
  fax?: string;
  email?: string;
  addressLine1?: string;
  city?: string;
  state?: string;
  zipCode?: string;
  licenseNumber?: string;
  licenseState?: string;
}

export interface AuditLog {
  id: number;
  entityType: string;
  entityId: string;
  action: string;
  oldValues?: string;
  newValues?: string;
  changedFields?: string;
  username: string;
  userGuid?: string;
  companyId?: string;
  notes?: string;
  ipAddress?: string;
  changedAt: string;
}
