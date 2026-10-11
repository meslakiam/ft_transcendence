import {
  Component,
  signal,
  computed,
  Input,
  input,
  Output,
  EventEmitter,
  output,
} from '@angular/core';

import { UserModel } from './user.model';
import { Card } from '../shared/card/card';


@Component({
  imports: [Card],
  selector: 'app-user',
  styleUrl: './user.css',
  templateUrl: './user.html'
})
export class User {
  @Input({ required: true }) 
  user!: UserModel;
  @Input({required: true}) selected!: boolean;

  // @Input({required: true}) id?: string;
  // @Input({required: true}) avatar?: string;
  // @Input({required: true}) fullName?: string;
  @Output() Select = new EventEmitter<string>();

  // avatar = input.required<string>();
  // fullName = input.required<string>();
  // imgPath = computed(() => `assets/users/${this.avatar()}`);
  // Select = output<string>();

  get imgPath() {
    return `assets/users/${this.user.avatar}`;
  }

  onUserSelected() {
    this.Select.emit(this.user.id);
  }
}
