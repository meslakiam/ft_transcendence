import { Component, inject, input } from '@angular/core';
import { TaskModel } from "./task.model";
import { Card } from '../shared/card/card';
import { DatePipe } from '@angular/common';
import { TaskService } from '../tasks/tasks.service';


@Component({
  imports: [Card, DatePipe],
  selector: 'app-task',
  styleUrl: './task.css',
  templateUrl: './task.html',
})
export class Task {
  task = input.required<TaskModel>();
  tasksService = inject(TaskService);
  
  onTaskComplete() {
    this.tasksService.deleteTaskById(this.task().id);
  }

}
