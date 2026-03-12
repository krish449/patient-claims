import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDividerModule } from '@angular/material/divider';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { ProviderService } from '../../../core/services/provider.service';

@Component({
  selector: 'app-provider-form',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, RouterLink,
    MatFormFieldModule, MatInputModule, MatSelectModule,
    MatButtonModule, MatIconModule, MatDividerModule,
    MatProgressSpinnerModule, MatSnackBarModule
  ],
  templateUrl: './provider-form.component.html',
  styleUrl: './provider-form.component.scss'
})
export class ProviderFormComponent implements OnInit {
  form!: FormGroup;
  isEdit = false;
  providerId?: string;
  saving = signal(false);

  readonly providerTypes = ['Physician', 'Nurse Practitioner', 'Physician Assistant', 'Physical Therapist', 'Psychologist', 'Chiropractor', 'Other'];
  readonly states = ['AL','AK','AZ','AR','CA','CO','CT','DE','FL','GA','HI','ID','IL','IN','IA','KS','KY','LA','ME','MD','MA','MI','MN','MS','MO','MT','NE','NV','NH','NJ','NM','NY','NC','ND','OH','OK','OR','PA','RI','SC','SD','TN','TX','UT','VT','VA','WA','WV','WI','WY'];

  constructor(
    private fb: FormBuilder,
    private route: ActivatedRoute,
    private router: Router,
    private providerService: ProviderService,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit() {
    this.form = this.fb.group({
      firstName: ['', Validators.required],
      lastName: ['', Validators.required],
      credentials: [''],
      npi: ['', [Validators.required, Validators.minLength(10), Validators.maxLength(10), Validators.pattern(/^\d{10}$/)]],
      specialty: [''],
      taxId: [''],
      providerType: [''],
      phone: [''],
      fax: [''],
      email: ['', Validators.email],
      addressLine1: [''],
      city: [''],
      state: [''],
      zipCode: [''],
      licenseNumber: [''],
      licenseState: ['']
    });

    this.providerId = this.route.snapshot.params['id'];
    this.isEdit = !!this.providerId && !this.route.snapshot.url.some(s => s.path === 'new');

    if (this.isEdit && this.providerId) {
      this.providerService.getById(this.providerId).subscribe(p => this.form.patchValue(p));
    }
  }

  save() {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.saving.set(true);

    const obs = this.isEdit && this.providerId
      ? this.providerService.update(this.providerId, this.form.value)
      : this.providerService.create(this.form.value);

    obs.subscribe({
      next: (p) => {
        this.snackBar.open(`Provider ${this.isEdit ? 'updated' : 'created'} successfully`, 'Close', { duration: 3000 });
        this.router.navigate(['/providers', p.id]);
      },
      error: () => {
        this.saving.set(false);
        this.snackBar.open('Error saving provider', 'Close', { duration: 3000 });
      }
    });
  }
}
