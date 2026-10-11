import { Component, signal } from '@angular/core';
import { Header } from './header/header';
import { User } from "./user/user"
import { UserModel } from './user/user.model';
import { DUMMY_USERS } from './dummy-users';
import { Tasks } from './tasks/tasks';

@Component({
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
  imports: [Header, User, Tasks]
})
export class App {
  protected readonly title = signal('essentials');
  users = DUMMY_USERS;
  selectedUser?: UserModel;

  onUserSelected(id?: string) {
    this.selectedUser = this.users.find((u) => u.id === id);
  }
}
