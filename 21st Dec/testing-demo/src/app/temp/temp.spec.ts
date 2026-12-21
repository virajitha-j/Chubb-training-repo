import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Temp } from './temp';

describe('Temp Component', () => {
  let component: Temp;
  let fixture: ComponentFixture<Temp>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Temp],
    }).compileComponents();

    fixture = TestBed.createComponent(Temp);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should initially display 24',()=>{
    expect(component.temperature()).toBe(24);
  });

  it('should increase the temperature',()=>{
    component.increase();
    expect(component.temperature()).toBe(25);
  });

  it('should decrease the temperature',()=>{
    component.decrease();
    expect(component.temperature()).toBe(23);
  });

  it('should inrease twice and reset',()=>{
    component.increase();
    component.increase();
    component.reset();
    expect(component.temperature()).toBe(24);
  });

  it('should not increase temperature beyond 30', () => {
  component.temperature.set(30);
  component.increase();
  expect(component.temperature()).toBe(30);
  });

  it('should not decrease temperature below 16',()=>{
    component.temperature.set(16);
    component.decrease();
    expect(component.temperature()).toBe(16);
  });

  it('should increase when button in clicked',()=>{
    let button = fixture.nativeElement.querySelector('#increase');

    button.click();

    fixture.detectChanges();

    let heading = fixture.nativeElement.querySelector('#temperature');

  expect(heading.textContent.trim()).toBe('25');
  });

  it('should decrease when button in clicked',()=>{
    let button = fixture.nativeElement.querySelector('#decrease');

    button.click();

    fixture.detectChanges();

    let heading = fixture.nativeElement.querySelector('#temperature');

    expect(heading.textContent.trim()).toBe('23');
  });

  it('should reset when button in clicked',()=>{
    let button = fixture.nativeElement.querySelector('#reset');

    button.click();

    fixture.detectChanges();

    let heading = fixture.nativeElement.querySelector('#temperature');

   expect(heading.textContent.trim()).toBe('24');
  })



});
