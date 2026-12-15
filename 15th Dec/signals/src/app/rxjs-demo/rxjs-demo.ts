/*import { Component, OnDestroy } from '@angular/core';
import { timer, Subscription } from 'rxjs';

@Component({
  selector: 'app-rxjs-demo',
  imports: [],
  templateUrl: './rxjs-demo.html',
  styleUrl: './rxjs-demo.css'
})
export class RxjsDemo implements OnDestroy {

  subscription?: Subscription;

  startObservable() {

    this.stopObservable();

    console.log('Started');

    this.subscription = timer(3000, 1000).subscribe({

      next: value => console.log('Timer fired:', value), // incremented by 1 every second after the initial delay of 3 seconds

      error: err => console.log('Error:', err),

      complete: () => console.log('Completed')

    });

  }

  stopObservable() {

    this.subscription?.unsubscribe();

  }

  ngOnDestroy() {

    this.stopObservable();

  }

}*/
/*import { Component } from '@angular/core';
import { Subject } from 'rxjs';

@Component({
  selector: 'app-rxjs-demo',
  imports: [],
  templateUrl: './rxjs-demo.html',
  styleUrl: './rxjs-demo.css'
})
export class RxjsDemo {

  startObservable() {

    let subject = new Subject<number>();

    subject.subscribe(value => {
      console.log('Subscriber 1:', value);
    });

    subject.subscribe(value => {
      console.log('Subscriber 2:', value);
    });

    subject.next(10);
    subject.next(20);
    subject.next(30);

    subject.complete();

  }

}*/

import { Component, OnDestroy } from '@angular/core';
import { Subject, Subscription } from 'rxjs';

@Component({
  selector: 'app-rxjs-demo',
  imports: [],
  templateUrl: './rxjs-demo.html',
  styleUrl: './rxjs-demo.css'
})
export class RxjsDemo implements OnDestroy {

  notifications = new Subject<string>();

  user1?: Subscription;
  user2?: Subscription;

  subscribeUser1() {

    this.user1?.unsubscribe();

    this.user1 = this.notifications.subscribe(message => {
      console.log('User 1:', message);
    });

  }

  subscribeUser2() {

    this.user2?.unsubscribe();

    this.user2 = this.notifications.subscribe(message => {
      console.log('User 2:', message);
    });

  }

  sendNotification() {

    this.notifications.next('New order received');

  }

  unsubscribeUser1() {

    this.user1?.unsubscribe();

  }

  unsubscribeUser2() {

    this.user2?.unsubscribe();

  }

  ngOnDestroy() {

    this.user1?.unsubscribe();
    this.user2?.unsubscribe();
    this.notifications.complete();

  }

}