import { Component } from '@angular/core';
import { ProductListComponent } from './product-list/product-list.component';
import { UserListComponent } from './user-list/user-list.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [ProductListComponent, UserListComponent],
  template: `
    <app-product-list></app-product-list>
    <hr />
    <app-user-list></app-user-list>
  `
})
export class AppComponent {
  title = 'product-frontend';
}
