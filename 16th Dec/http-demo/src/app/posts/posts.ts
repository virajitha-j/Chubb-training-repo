import { Component,inject,signal } from '@angular/core';
import { PostsService,Post } from '../posts-service';

@Component({
  selector: 'app-posts',
  imports: [],
  templateUrl: './posts.html',
  styleUrl: './posts.css',
})
export class Posts {
  postService=inject(PostsService);

  post=signal<Post[]>([]);
  message=signal(``);

  //get all posts
  loadPosts(){
    this.postService.getPosts().subscribe({

      next: (data) => {
        this.post.set(data);
        this.message.set('Posts loaded');
    },
    error: (err) => {
        console.log(err);
        this.message.set('Unable to load posts');
      }
  });
  }

  //get post by id
  getPost(id:number){
    this.postService.getPostById(id).subscribe({
      next:(d)=>{
        console.log(d);
        this.message.set('Post found:'+d.title);
      },
      error: (err) => {
        console.log(err);
        this.message.set('Post could not be retrieved');
      }
    })
  }
  // POST - ADD USER
    addPost() {
  
      const newPost = {
        userId:11,
        title:'abcdef',
        body:'djedijedepde hwjqwleee'
      };
  
      this.postService.addPost(newPost).subscribe({
  
        next: (data) => {
  
          console.log('Created:', data);
  
          this.post.update(oldPosts => [
            ...oldPosts,
            data
          ]);
  
          this.message.set('Post created successfully');
  
        },
  
        error: (err) => {
          console.log(err);
          this.message.set('Unable to create post');
        }
  
      });
  
    }
  
    // PUT - UPDATE ENTIRE post
    updatePost(post: Post) {
  
      const updatedPost = {
        ...post,
        title: 'Updated Post'
      };
  
      this.postService.updatePost(post.id, updatedPost).subscribe({
  
        next: (data) => {
  
          console.log('Updated:', data);
  
          this.post.update(oldPosts =>
            oldPosts.map(p=> p.id === post.id ? data : p)
          );
  
          this.message.set('Post updated successfully');
  
        },
  
        error: (err) => {
          console.log(err);
          this.message.set('Unable to update post');
        }
  
      });
  
    }
  
    // PATCH - UPDATE body  ONLY
    updateBody(id: number) {
  
      this.postService.patchPost(id, {
        body: 'updated@example.com'
      }).subscribe({
  
        next: (data) => {
  
          console.log('Patched:', data);
  
          this.post.update(oldPosts =>
            oldPosts.map(u =>
              u.id === id ? { ...u, ...data } : u
            )
          );
  
          this.message.set('Body updated successfully');
  
        },
  
        error: (err) => {
          console.log(err);
          this.message.set('Unable to update body');
        }
  
      });
  
    }
  
    // DELETE USER
    deletePost(id: number) {
  
      this.postService.deletePost(id).subscribe({
  
        next: () => {
  
          console.log('Deleted:', id);
  
          this.post.update(oldUsers =>
            oldUsers.filter(u => u.id !== id)
          );
  
          this.message.set('Post deleted successfully');
  
        },
  
        error: (err) => {
          console.log(err);
          this.message.set('Unable to delete post');
        }
  
      });
  
    }
  
}

