import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CartBehaviourSubject } from './cart-behaviour-subject';

describe('CartBehaviourSubject', () => {
  let component: CartBehaviourSubject;
  let fixture: ComponentFixture<CartBehaviourSubject>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CartBehaviourSubject],
    }).compileComponents();

    fixture = TestBed.createComponent(CartBehaviourSubject);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
