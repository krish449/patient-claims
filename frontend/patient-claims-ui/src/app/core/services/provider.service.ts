import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CreateProvider, Provider, ProviderListItem, AuditLog } from '../models/provider.model';
import { PagedResult } from '../models/patient.model';

@Injectable({ providedIn: 'root' })
export class ProviderService {
  private readonly baseUrl = 'http://localhost:5025/api/providers';
  private readonly auditUrl = 'http://localhost:5025/api/audit';

  // Demo audit context headers — in production these would come from the JWT / auth service
  private readonly auditHeaders = new HttpHeaders({
    'X-User-Guid':   '22222222-2222-2222-2222-222222222222',  // billing.mgr
    'X-Company-Id':  'a1b2c3d4-e5f6-7890-abcd-ef1234567890'   // Dallas Clinic Health
  });

  constructor(private http: HttpClient) {}

  getAll(search?: string, isActive?: boolean, page = 1, pageSize = 20): Observable<PagedResult<ProviderListItem>> {
    let params = new HttpParams().set('page', page).set('pageSize', pageSize);
    if (search) params = params.set('search', search);
    if (isActive !== undefined) params = params.set('isActive', isActive);
    return this.http.get<PagedResult<ProviderListItem>>(this.baseUrl, { params });
  }

  getById(id: string): Observable<Provider> {
    return this.http.get<Provider>(`${this.baseUrl}/${id}`);
  }

  create(dto: CreateProvider): Observable<Provider> {
    return this.http.post<Provider>(this.baseUrl, dto, { headers: this.auditHeaders });
  }

  update(id: string, dto: CreateProvider): Observable<Provider> {
    return this.http.put<Provider>(`${this.baseUrl}/${id}`, dto, { headers: this.auditHeaders });
  }

  delete(id: string, notes?: string): Observable<void> {
    const headers = notes
      ? this.auditHeaders.set('X-Audit-Notes', notes)
      : this.auditHeaders;
    return this.http.delete<void>(`${this.baseUrl}/${id}`, { headers });
  }

  getAuditLogs(entity: string, entityId: string, page = 1, pageSize = 20): Observable<PagedResult<AuditLog>> {
    const params = new HttpParams()
      .set('entity', entity)
      .set('entityId', entityId)
      .set('page', page)
      .set('pageSize', pageSize);
    return this.http.get<PagedResult<AuditLog>>(this.auditUrl, { params });
  }
}
