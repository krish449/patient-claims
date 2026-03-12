import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MatTabsModule } from '@angular/material/tabs';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatTableModule } from '@angular/material/table';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ProviderService } from '../../../core/services/provider.service';
import { Provider, AuditLog } from '../../../core/models/provider.model';

@Component({
  selector: 'app-provider-detail',
  standalone: true,
  imports: [
    CommonModule, RouterLink,
    MatTabsModule, MatButtonModule, MatIconModule,
    MatChipsModule, MatTableModule, MatTooltipModule, MatProgressSpinnerModule
  ],
  templateUrl: './provider-detail.component.html',
  styleUrl: './provider-detail.component.scss'
})
export class ProviderDetailComponent implements OnInit {
  provider = signal<Provider | null>(null);
  auditLogs = signal<AuditLog[]>([]);
  auditLoading = signal(false);
  auditColumns = ['changedAt', 'action', 'changedBy', 'changedFields'];

  constructor(private route: ActivatedRoute, private providerService: ProviderService) {}

  ngOnInit() {
    const id = this.route.snapshot.params['id'];
    this.providerService.getById(id).subscribe(p => this.provider.set(p));
    this.auditLoading.set(true);
    this.providerService.getAuditLogs('Provider', id).subscribe({
      next: res => { this.auditLogs.set(res.items); this.auditLoading.set(false); },
      error: () => this.auditLoading.set(false)
    });
  }

  parseFields(json?: string): string {
    if (!json) return '—';
    try {
      const arr = JSON.parse(json);
      return Array.isArray(arr) ? arr.join(', ') : json;
    } catch { return json; }
  }
}
