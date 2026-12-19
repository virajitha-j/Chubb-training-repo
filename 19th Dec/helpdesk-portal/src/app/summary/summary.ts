
import { Component, computed, inject } from '@angular/core';
import { Ticket } from '../ticket';

@Component({
  selector: 'app-summary',
  imports: [],
  templateUrl: './summary.html',
  styleUrl: './summary.css'
})
export class Summary {

  ticketService = inject(Ticket);

  totalTickets = computed(() => this.ticketService.tickets().length);

  openTickets = computed(() =>
    this.ticketService.tickets().filter(t => t.status === 'Open').length
  );

  resolvedTickets = computed(() =>
    this.ticketService.tickets().filter(t => t.status === 'Resolved').length
  );

  highPriority = computed(() =>
    this.ticketService.tickets().filter(t => t.priority === 'High').length
  );

  mediumPriority = computed(() =>
    this.ticketService.tickets().filter(t => t.priority === 'Medium').length
  );

  lowPriority = computed(() =>
    this.ticketService.tickets().filter(t => t.priority === 'Low').length
  );
}
