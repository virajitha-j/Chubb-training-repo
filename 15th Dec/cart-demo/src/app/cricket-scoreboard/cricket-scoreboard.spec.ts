import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CricketScoreboard } from './cricket-scoreboard';

describe('CricketScoreboard', () => {
  let component: CricketScoreboard;
  let fixture: ComponentFixture<CricketScoreboard>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CricketScoreboard],
    }).compileComponents();

    fixture = TestBed.createComponent(CricketScoreboard);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
