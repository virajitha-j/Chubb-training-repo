import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EmpExperience } from './emp-experience';

describe('EmpExperience', () => {
  let component: EmpExperience;
  let fixture: ComponentFixture<EmpExperience>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EmpExperience],
    }).compileComponents();

    fixture = TestBed.createComponent(EmpExperience);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
