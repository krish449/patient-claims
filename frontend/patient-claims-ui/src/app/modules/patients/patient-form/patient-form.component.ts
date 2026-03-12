import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FormBuilder, FormGroup, FormArray, Validators, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDividerModule } from '@angular/material/divider';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { PatientService } from '../../../core/services/patient.service';

@Component({
  selector: 'app-patient-form',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, RouterLink,
    MatFormFieldModule, MatInputModule, MatSelectModule,
    MatButtonModule, MatIconModule, MatDatepickerModule,
    MatNativeDateModule, MatDividerModule,
    MatProgressSpinnerModule, MatSnackBarModule
  ],
  templateUrl: './patient-form.component.html',
  styleUrl: './patient-form.component.scss'
})
export class PatientFormComponent implements OnInit {
  form!: FormGroup;
  isEdit = false;
  patientId?: string;
  saving = signal(false);

  readonly genders = ['Male', 'Female', 'Non-binary', 'Unknown'];
  readonly states = ['AL','AK','AZ','AR','CA','CO','CT','DE','FL','GA','HI','ID','IL','IN','IA',
    'KS','KY','LA','ME','MD','MA','MI','MN','MS','MO','MT','NE','NV','NH','NJ','NM','NY','NC',
    'ND','OH','OK','OR','PA','RI','SC','SD','TN','TX','UT','VT','VA','WA','WV','WI','WY'];
  readonly insuranceTypes = ['Primary', 'Secondary', 'Tertiary'];

  constructor(
    private fb: FormBuilder,
    private route: ActivatedRoute,
    private router: Router,
    private patientService: PatientService,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit() {
    this.buildForm();
    this.patientId = this.route.snapshot.params['id'];
    this.isEdit = !!this.patientId && !this.route.snapshot.url.some(s => s.path === 'new');

    if (this.isEdit && this.patientId) {
      this.patientService.getById(this.patientId).subscribe(p => {
        this.form.patchValue(p);
        p.insuranceInfos.forEach(i => this.insuranceArray.push(this.buildInsuranceGroup(i)));
      });
    } else {
      this.addInsurance();
    }
  }

  get insuranceArray(): FormArray {
    return this.form.get('insuranceInfos') as FormArray;
  }

  buildForm() {
    this.form = this.fb.group({
      firstName: ['', Validators.required],
      middleName: [''],
      lastName: ['', Validators.required],
      dateOfBirth: ['', Validators.required],
      gender: [''],
      ssn: ['', [Validators.maxLength(11)]],
      addressLine1: [''],
      addressLine2: [''],
      city: [''],
      state: [''],
      zipCode: [''],
      phone: [''],
      email: ['', Validators.email],
      emergencyContactName: [''],
      emergencyContactPhone: [''],
      emergencyContactRelationship: [''],
      insuranceInfos: this.fb.array([])
    });
  }

  buildInsuranceGroup(data?: any): FormGroup {
    return this.fb.group({
      insuranceType: [data?.insuranceType || 'Primary'],
      insuranceCompanyName: [data?.insuranceCompanyName || '', Validators.required],
      policyNumber: [data?.policyNumber || ''],
      groupNumber: [data?.groupNumber || ''],
      policyHolderName: [data?.policyHolderName || ''],
      policyHolderRelationship: [data?.policyHolderRelationship || ''],
      effectiveDate: [data?.effectiveDate || ''],
      terminationDate: [data?.terminationDate || '']
    });
  }

  addInsurance() { this.insuranceArray.push(this.buildInsuranceGroup()); }

  removeInsurance(index: number) { this.insuranceArray.removeAt(index); }

  save() {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.saving.set(true);

    const dto = { ...this.form.value };
    const obs = this.isEdit && this.patientId
      ? this.patientService.update(this.patientId, dto)
      : this.patientService.create(dto);

    obs.subscribe({
      next: (p) => {
        this.snackBar.open(`Patient ${this.isEdit ? 'updated' : 'created'} successfully`, 'Close', { duration: 3000 });
        this.router.navigate(['/patients', p.id]);
      },
      error: () => {
        this.saving.set(false);
        this.snackBar.open('Error saving patient', 'Close', { duration: 3000 });
      }
    });
  }
}
