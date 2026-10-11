import { Component, Input } from '@angular/core';
import { Task } from '../task/task';
import { UserModel } from '../user/user.model';
import { NewTask } from '../new-task/new-task';
import { TaskService } from './tasks.service';

@Component({
  imports: [Task, NewTask],
  selector: 'app-tasks',
  styleUrl: './tasks.css',
  templateUrl: './tasks.html',
})
export class Tasks {
  @Input({ required: true }) selectedUser!: UserModel;
  isNewTaskHidden = true;

  constructor(private tasksService: TaskService) {}

  get selectedUserTasks() {
    return this.tasksService.getUserTasks(this.selectedUser.id);
  }

  onNewTaskClicked() {
    this.isNewTaskHidden = false;
  }

  onNewTaskDone() {
    this.isNewTaskHidden = true;
  }
}
