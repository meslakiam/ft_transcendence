import { Component, inject, input } from '@angular/core';
// import { DatePipe } from '@angular/common';

import { type Task as TaskModel } from './task.model';
// import { Card } from '../../shared/card/card';
import { TasksService } from '../tasks.service';

@Component({
  selector: 'app-task',
  templateUrl: './task.html',
  styleUrl: './task.css',
  // imports: [Card, DatePipe],
  standalone: false
})
export class Task {
  task = input.required<TaskModel>();
  private tasksService = inject(TasksService);

  onCompleteTask() {
    this.tasksService.removeTask(this.task().id);
  }
}
