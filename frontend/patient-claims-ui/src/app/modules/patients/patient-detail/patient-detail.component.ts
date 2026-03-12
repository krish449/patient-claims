import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MatTabsModule } from '@angular/material/tabs';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatDividerModule } from '@angular/material/divider';
import { MatTableModule } from '@angular/material/table';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { PatientService } from '../../../core/services/patient.service';
import { ProviderService } from '../../../core/services/provider.service';
import { Patient } from '../../../core/models/patient.model';
import { AuditLog } from '../../../core/models/provider.model';

@Component({
  selector: 'app-patient-detail',
  standalone: true,
  imports: [
    CommonModule, RouterLink,
    MatTabsModule, MatButtonModule, MatIconModule,
    MatChipsModule, MatDividerModule, MatTableModule,
    MatTooltipModule, MatProgressSpinnerModule
  ],
  templateUrl: './patient-detail.component.html',
  styleUrl: './patient-detail.component.scss'
})
export class PatientDetailComponent implements OnInit {
  patient = signal<Patient | null>(null);
  auditLogs = signal<AuditLog[]>([]);
  auditLoading = signal(false);

  auditColumns = ['changedAt', 'action', 'changedBy', 'changedFields'];

  constructor(
    private route: ActivatedRoute,
    private patientService: PatientService,
    private providerService: ProviderService
  ) {}

  ngOnInit() {
    const id = this.route.snapshot.params['id'];
    this.patientService.getById(id).subscribe(p => this.patient.set(p));
    this.loadAudit(id);
  }

  loadAudit(id: string) {
    this.auditLoading.set(true);
    this.providerService.getAuditLogs('Patient', id).subscribe({
      next: res => { this.auditLogs.set(res.items); this.auditLoading.set(false); },
      error: () => this.auditLoading.set(false)
    });
  }

  parseJson(json?: string): string {
    if (!json) return '—';
    try {
      const obj = JSON.parse(json);
      return Array.isArray(obj) ? obj.join(', ') : JSON.stringify(obj, null, 2);
    } catch { return json; }
  }

  getAge(dob: string): number {
    return Math.floor((Date.now() - new Date(dob).getTime()) / (365.25 * 24 * 60 * 60 * 1000));
  }
}
