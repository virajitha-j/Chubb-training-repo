import { TestBed } from '@angular/core/testing';

import { Library } from './library';
import { describe, it, expect, beforeEach } from 'vitest';


describe('Library Service', () => {
  let service: Library;

  beforeEach(() => { //Arrange
    TestBed.configureTestingModule({});
    service = TestBed.inject(Library);
  });

  it('should check initial book count', () => {
    let result=service.getAvailableBooks();
    expect(result).toBe(50);
  });

  it(
    'should add 10 books',()=>{
    service.addBooks(10);
    expect(service.getAvailableBooks()).toBe(60);
  });
  
  it('should borrow 5 books',()=>{
    service.borrowBooks(5);
    expect(service.getAvailableBooks()).toBe(45);
  });

  it('should attempt to borrow 60 books and get rejected',()=>{
     service.borrowBooks(60);
    expect(service.getAvailableBooks()).toBe(50);
  });

  it('should check availabilty of 20 books',()=>{
    let result=service.isAvailable(20);
    expect(result).toBe(true);
  });

  it('should check availability of 100 books', () => {
    let result = service.isAvailable(100);
    expect(result).toBe(false);

  });

  it('should reject adding negative quantity',()=>{
    service.addBooks(-10);
    expect(service.getAvailableBooks()).toBe(50);
  });
});
