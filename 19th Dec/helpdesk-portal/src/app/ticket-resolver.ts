
import { inject } from '@angular/core';
import { ResolveFn } from '@angular/router';
import { Ticket, TicketData } from './ticket';
import { timer, map } from 'rxjs';

export const ticketResolver: ResolveFn<TicketData | undefined> = (route) => {

  const ticketService = inject(Ticket);

  const id = Number(route.paramMap.get('id'));

  return timer(3000).pipe(
    map(() => ticketService.getTicket(id))
  );

};
