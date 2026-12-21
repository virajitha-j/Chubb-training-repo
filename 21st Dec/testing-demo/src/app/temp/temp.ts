import { Component, signal } from '@angular/core';

@Component({
  selector: 'app-temp',
  imports: [],
  templateUrl: './temp.html',
  styleUrl: './temp.css',
})
export class Temp {
  temperature = signal(24);

  increase(){
    if(this.temperature()<30){
    this.temperature.update(value=>value+1);
    }
  }
  decrease(){
    if(this.temperature()>16){
      this.temperature.update(value=>value-1);
    }
  }
  reset(){
    this.temperature.set(24);
  }
}
