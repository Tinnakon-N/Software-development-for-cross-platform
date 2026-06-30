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

  newUser: Partial<User> = { fullName: '', gmail: '', password: '' };

  constructor(private userService: UserService) {}

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.userService.getAll().subscribe({
      next: (data) => {
        this.users = data;
        this.errorMessage = '';
      },
      error: (err) => (this.errorMessage = 'ไม่สามารถโหลดข้อมูลผู้ใช้ได้: ' + err.message)
    });
  }

  addUser(): void {
    if (!this.newUser.fullName || !this.newUser.gmail) {
      this.errorMessage = 'กรุณากรอกข้อมูลชื่อและอีเมล';
      return;
    }

    this.userService.create(this.newUser).subscribe({
      next: () => {
        this.newUser = { fullName: '', gmail: '', password: '' };
        this.errorMessage = '';
        this.loadUsers();
      },
      error: (err) => (this.errorMessage = 'เพิ่มผู้ใช้ไม่สำเร็จ: ' + err.message)
    });
  }

  deleteUser(id: number): void {
    if (confirm('คุณแน่ใจหรือไม่ว่าต้องการลบผู้ใช้นี้?')) {
      this.userService.delete(id).subscribe({
        next: () => {
          this.errorMessage = '';
          this.loadUsers();
        },
        error: (err) => (this.errorMessage = 'ลบผู้ใช้ไม่สำเร็จ: ' + err.message)
      });
    }
  }
}
