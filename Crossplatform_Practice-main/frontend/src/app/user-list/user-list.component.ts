import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { User } from '../models/user.model';
import { UserService } from '../services/user.service';

@Component({
  selector: 'app-user-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './user-list.component.html',
  styleUrls: ['./user-list.component.css']
})
export class UserListComponent implements OnInit {
  users: User[] = [];
  errorMessage = '';

  // ใช้สำหรับฟอร์มเพิ่มผู้ใช้ใหม่
  newUser: Partial<User> = { username: '', role: '', fullName: '', email: '', phone: '' };

  constructor(private userService: UserService) {}

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.userService.getAll().subscribe({
      next: (data) => (this.users = data),
      error: (err) => (this.errorMessage = 'ไม่สามารถโหลดข้อมูลผู้ใช้ได้: ' + err.message)
    });
  }

  addUser(): void {
    if (!this.newUser.username) return;

    this.userService.create(this.newUser).subscribe({
      next: () => {
        this.newUser = { username: '', role: '', fullName: '', email: '', phone: '' };
        this.loadUsers();
      },
      error: (err) => (this.errorMessage = 'เพิ่มผู้ใช้ไม่สำเร็จ: ' + err.message)
    });
  }

  deleteUser(id: number): void {
    this.userService.delete(id).subscribe({
      next: () => this.loadUsers(),
      error: (err) => (this.errorMessage = 'ลบผู้ใช้ไม่สำเร็จ: ' + err.message)
    });
  }
}
