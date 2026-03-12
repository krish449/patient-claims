import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTooltipModule } from '@angular/material/tooltip';
import { ProviderService } from '../../../core/services/provider.service';
import { ProviderListItem } from '../../../core/models/provider.model';

@Component({
  selector: 'app-provider-list',
  standalone: true,
  imports: [
    CommonModule, RouterLink, FormsModule,
    MatTableModule, MatPaginatorModule, MatFormFieldModule,
    MatInputModule, MatButtonModule, MatIconModule,
    MatChipsModule, MatProgressSpinnerModule, MatTooltipModule
  ],
  templateUrl: './provider-list.component.html',
  styleUrl: './provider-list.component.scss'
})
export class ProviderListComponent implements OnInit {
  displayedColumns = ['fullName', 'npi', 'specialty', 'providerType', 'phone', 'status', 'actions'];
  providers = signal<ProviderListItem[]>([]);
  totalCount = signal(0);
  loading = signal(false);

  search = '';
  page = 0;
  pageSize = 20;

  constructor(private providerService: ProviderService) {}

  ngOnInit() { this.load(); }

  load() {
    this.loading.set(true);
    this.providerService.getAll(this.search || undefined, undefined, this.page + 1, this.pageSize)
      .subscribe({
        next: res => {
          this.providers.set(res.items);
          this.totalCount.set(res.totalCount);
          this.loading.set(false);
        },
        error: () => this.loading.set(false)
      });
  }

  onSearch() { this.page = 0; this.load(); }

  onPage(e: PageEvent) { this.page = e.pageIndex; this.pageSize = e.pageSize; this.load(); }
}
