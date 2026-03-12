export interface InsuranceInfo {
  id: string;
  insuranceType: string;
  insuranceCompanyName: string;
  policyNumber?: string;
  groupNumber?: string;
  policyHolderName?: string;
  policyHolderDOB?: string;
  policyHolderRelationship?: string;
  effectiveDate?: string;
  terminationDate?: string;
}

export interface Patient {
  id: string;
  firstName: string;
  middleName?: string;
  lastName: string;
  fullName: string;
  dateOfBirth: string;
  gender?: string;
  ssn?: string;
  addressLine1?: string;
  addressLine2?: string;
  city?: string;
  state?: string;
  zipCode?: string;
  phone?: string;
  email?: string;
  emergencyContactName?: string;
  emergencyContactPhone?: string;
  emergencyContactRelationship?: string;
  isActive: boolean;
  createdAt: string;
  createdBy: string;
  updatedAt?: string;
  updatedBy?: string;
  insuranceInfos: InsuranceInfo[];
}

export interface PatientListItem {
  id: string;
  fullName: string;
  dateOfBirth: string;
  phone?: string;
  email?: string;
  primaryInsurance?: string;
  isActive: boolean;
}

export interface CreatePatient {
  firstName: string;
  middleName?: string;
  lastName: string;
  dateOfBirth: string;
  gender?: string;
  ssn?: string;
  addressLine1?: string;
  addressLine2?: string;
  city?: string;
  state?: string;
  zipCode?: string;
  phone?: string;
  email?: string;
  emergencyContactName?: string;
  emergencyContactPhone?: string;
  emergencyContactRelationship?: string;
  insuranceInfos: Partial<InsuranceInfo>[];
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}
