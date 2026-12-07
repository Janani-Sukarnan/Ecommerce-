

import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Header } from './shared/header/header';
import { Navbar } from './shared/navbar/navbar';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, Header, Navbar],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

  // Parent component property
  customerName = 'Janani';

  // Receives an event from the Header component
  onCustomerChanged(newName: string): void {
    this.customerName = newName;
  }
}

