import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-page-header',
  standalone: true,
  template: `
    <h2>{{ title }}</h2>
    <p>{{ subtitle }}</p>
  `
})
export class PageHeader {
  @Input() title = '';
  @Input() subtitle = '';
}