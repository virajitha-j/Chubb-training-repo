import { Injectable,inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { User } from './user-service';

export interface Post{
  userId:number;
  id:number;
  title:string;
  body:string;
}

@Injectable({
  providedIn: 'root',
})
export class PostsService {
  private http=inject(HttpClient);

  private apiUrl='https://jsonplaceholder.typicode.com/posts';

  getPosts(){
    return this.http.get<Post[]>(this.apiUrl);
  }

  getPostById(id:number){
    return this.http.get<Post>(`${this.apiUrl}/${id}`);
  }

  addPost(post: Omit<Post,'id'>){
    return this.http.post<Post>(this.apiUrl,post);
  }

  updatePost(id:number,post:Post){
    return this.http.put<Post>(
      `${this.apiUrl}/${id}`, post
    );
  }

  patchPost(id:number,post:Partial<Post>){
    return this.http.post<Post>(
      `${this.apiUrl}/${id}`,post
    );
  }


  deletePost(id:number){
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
