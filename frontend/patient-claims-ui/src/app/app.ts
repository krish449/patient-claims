import { Component } from '@angular/core';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';

@Component({
  selector: 'app-root',
  imports: [
    RouterOutlet, RouterLink, RouterLinkActive,
    MatSidenavModule, MatToolbarModule, MatListModule,
    MatIconModule, MatButtonModule, MatChipsModule
  ],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  readonly title = 'PatientClaims';

  readonly navItems = [
    { label: 'Patients',  icon: 'people',           route: '/patients' },
    { label: 'Providers', icon: 'medical_services',  route: '/providers' },
    { label: 'Claims',    icon: 'receipt_long',      route: '/claims',    soon: true },
    { label: 'Scheduling',icon: 'calendar_today',    route: '/scheduling',soon: true },
    { label: 'Payments',  icon: 'payments',          route: '/payments',  soon: true },
    { label: 'Reports',   icon: 'bar_chart',         route: '/reports',   soon: true },
  ];
}
