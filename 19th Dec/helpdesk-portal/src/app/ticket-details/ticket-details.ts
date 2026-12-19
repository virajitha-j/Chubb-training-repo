
import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Ticket, TicketData } from '../ticket';

@Component({
  selector: 'app-ticket-details',
  imports: [],
  templateUrl: './ticket-details.html',
  styleUrl: './ticket-details.css'
})
export class TicketDetails {

  route = inject(ActivatedRoute);
  router = inject(Router);
  ticketService = inject(Ticket);

  ticket = this.route.snapshot.data['ticket'] as TicketData | undefined;

  resolveTicket() {

    if (this.ticket) {

      this.ticketService.resolveTicket(this.ticket.id);

      this.ticket = this.ticketService.getTicket(this.ticket.id);

    }

  }

  goBack() {
    this.router.navigate(['/dashboard/tickets']);
  }

}
