import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class Library {
  books_avail:number=50;
  
  getAvailableBooks():number{
    return this.books_avail;
  }

  addBooks(quantity:number){
    if(quantity>0){
      this.books_avail+=quantity;
    }
  }

  borrowBooks(quantity:number){
    if(quantity> 0 && this.books_avail>=quantity){
      this.books_avail-=quantity;
    }
  }

  returnBooks(quantity:number){
    if(quantity>0){
      this.books_avail+=quantity;
    }
  }

  isAvailable(quantity:number):boolean{
   return quantity>=0 && this.books_avail>=quantity;
  }
}
