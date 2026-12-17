
import { Component } from '@angular/core';
import { CurrencyPipe } from '@angular/common';

import { EmpgradePipe } from './empgrade-pipe';
import { DiscountPipe } from './discount-pipe';
import { FilesizePipe } from './filesize-pipe';
import { Card } from './card/card';

@Component({
  selector: 'app-root',
  imports: [Card
  ],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

}
