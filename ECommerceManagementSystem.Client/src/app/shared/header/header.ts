
import { Component, Input, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'app-header',
  imports: [],
  templateUrl: './header.html',
  styleUrl: './header.css',
})
export class Header {

  // Receives customer name from the parent (App)
  @Input() customerName: string = 'Customer';

  // Sends an event from Header to the parent (App)
  @Output() customerChanged = new EventEmitter<string>();

  switchToGuest(): void {
    this.customerChanged.emit('Guest');
  }
}
