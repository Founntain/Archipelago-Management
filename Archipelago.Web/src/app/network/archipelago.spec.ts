import { TestBed } from '@angular/core/testing';
import { Archipelago } from './archipelago';

describe('Archipelago', () => {
  let service: Archipelago;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(Archipelago);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
