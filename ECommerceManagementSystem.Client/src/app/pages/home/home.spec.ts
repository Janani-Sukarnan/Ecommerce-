
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach } from 'vitest';
import { Home } from './home';

describe('Home Component', () => {
  let component: Home;
  let fixture: ComponentFixture<Home>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Home]
    }).compileComponents();

    fixture = TestBed.createComponent(Home);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the Home component', () => {
    expect(component).toBeTruthy();
  });

  it('should display the store name', () => {
    expect(component.storeName).toBe('E-Commerce Store');
  });

  it('should display the welcome message', () => {
    expect(component.message).toBe('Welcome! Explore our products.');
  });

  it('should update the message when Explore Products is clicked', () => {
    component.exploreProducts();

    expect(component.message).toBe('You are exploring 25 products!');
  });
});
