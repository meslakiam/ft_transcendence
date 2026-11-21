import { Component, computed, inject, input, signal } from '@angular/core';

// import { Task } from './task/task';
// import { NewTask } from './new-task/new-task';
import { TasksService } from './tasks.service';

@Component({
  selector: 'app-tasks',
  templateUrl: './tasks.html',
  styleUrl: './tasks.css',
  // imports: [Task, NewTask],
  standalone: false
})
export class Tasks {
  userId = input.required<string>();
  name = input.required<string>();
  isAddingTask = signal(false);

  private tasksService = inject(TasksService);

  selectedUserTasks = computed(() =>
    this.tasksService
      .allTasks()
      .filter((task) => task.userId === this.userId())
  );

  onStartAddTask() {
    this.isAddingTask.set(true);
  }

  onCloseAddTask() {
    this.isAddingTask.set(false);
  }
}
