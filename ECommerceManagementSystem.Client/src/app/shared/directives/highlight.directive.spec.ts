import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { HighlightDirective } from './highlight.directive';
import { describe, it, expect, beforeEach } from 'vitest';

@Component({
  standalone: true,
  imports: [HighlightDirective],
  template: `<p appHighlight>Test highlight</p>`
})
class TestHostComponent {}

describe('HighlightDirective', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [TestHostComponent]
    });
  });

  it('should create the directive', () => {
    const fixture = TestBed.createComponent(TestHostComponent);
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('p')).toBeTruthy();
  });

  it('should highlight the element on mouse enter', () => {
    const fixture = TestBed.createComponent(TestHostComponent);
    fixture.detectChanges();

    const element = fixture.nativeElement.querySelector('p');

    element.dispatchEvent(new MouseEvent('mouseenter'));
    expect(element.style.backgroundColor).toBe('rgb(239, 246, 255)');
  });

  it('should remove the highlight on mouse leave', () => {
    const fixture = TestBed.createComponent(TestHostComponent);
    fixture.detectChanges();

    const element = fixture.nativeElement.querySelector('p');

    element.dispatchEvent(new MouseEvent('mouseenter'));
    element.dispatchEvent(new MouseEvent('mouseleave'));

    expect(element.style.backgroundColor).toBe('');
  });
});