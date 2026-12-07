
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { describe, it, expect, beforeEach } from 'vitest';
import { Header } from './header';

describe('Header Component', () => {
  let component: Header;
  let fixture: ComponentFixture<Header>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Header]
    }).compileComponents();

    fixture = TestBed.createComponent(Header);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the Header component', () => {
    expect(component).toBeTruthy();
  });

  it('should display the default customer name', () => {
    expect(fixture.nativeElement.textContent).toContain('Customer');
  });

  it('should display the updated customer name', () => {
  fixture.componentRef.setInput('customerName', 'Janani');
  fixture.detectChanges();

  expect(fixture.nativeElement.textContent).toContain('Janani');
});

  it('should emit Guest when Switch to Guest is clicked', () => {
    let emittedName = '';

    component.customerChanged.subscribe((name: string) => {
      emittedName = name;
    });

    const button: HTMLButtonElement =
      fixture.nativeElement.querySelector('button');

    button.click();

    expect(emittedName).toBe('Guest');
  });
});
