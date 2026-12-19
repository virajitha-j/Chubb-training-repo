
import { Injectable, signal } from '@angular/core';

export interface TicketData {
  id: number;
  title: string;
  description: string;
  department: string;
  priority: string;
  status: string;
  createdBy: string;
  createdAt: string;
}

@Injectable({
  providedIn: 'root'
})
export class Ticket {

  tickets = signal<TicketData[]>([
    {
      id: 101,
      title: 'Laptop not working',
      description: 'My laptop is not starting.',
      department: 'IT',
      priority: 'High',
      status: 'Resolved',
      createdBy: 'John',
      createdAt: '2026-12-15'
    },
    {
      id: 102,
      title: 'VPN connection failed',
      description: 'Unable to connect to company VPN.',
      department: 'Finance',
      priority: 'High',
      status: 'Resolved',
      createdBy: 'Sarah',
      createdAt: '2026-12-15'
    },
    {
      id: 103,
      title: 'Password reset',
      description: 'Need help resetting my password.',
      department: 'HR',
      priority: 'Low',
      status: 'Resolved',
      createdBy: 'David',
      createdAt: '2026-12-16'
    },
    {
      id: 104,
      title: 'Printer not responding',
      description: 'The printer is not responding.',
      department: 'HR',
      priority: 'Medium',
      status: 'Open',
      createdBy: 'Emily',
      createdAt: '2026-12-17'
    },
    {
      id: 105,
      title: 'Software installation',
      description: 'Need software installed.',
      department: 'IT',
      priority: 'Low',
      status: 'Resolved',
      createdBy: 'Alex',
      createdAt: '2026-12-17'
    },
    {
      id: 106,
      title: 'Email access issue',
      description: 'Unable to access company email.',
      department: 'Finance',
      priority: 'Medium',
      status: 'Open',
      createdBy: 'Emily',
      createdAt: '2026-12-18'
    }
  ]);

  getTicket(id: number) {
    return this.tickets().find(t => t.id === id);
  }

  resolveTicket(id: number) {
    this.tickets.update(items =>
      items.map(t =>
        t.id === id ? { ...t, status: 'Resolved' } : t
      )
    );
  }
}
