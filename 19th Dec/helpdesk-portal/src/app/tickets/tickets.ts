
import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Ticket } from '../ticket';
import { Auth } from '../auth';

@Component({
  selector: 'app-tickets',
  imports: [RouterLink],
  templateUrl: './tickets.html',
  styleUrl: './tickets.css'
})
export class Tickets {

  ticketService = inject(Ticket);
  auth = inject(Auth);

  tickets = this.ticketService.tickets;
}
