import { Component, EventEmitter, inject, Input, Output } from '@angular/core';
import { NewTaskModel as NewTaskModel } from '../task/task.model';
import { FormsModule } from '@angular/forms';
import { TaskService } from '../tasks/tasks.service';
import { required } from '@angular/forms/signals';


@Component({
  imports: [FormsModule],
  selector: 'app-new-task',
  styleUrl: './new-task.css',
  templateUrl: './new-task.html',
})
export class NewTask {
  @Input({required: true}) userId!: string; 
  @Output() newTaskDone = new EventEmitter<void>();
  tasksService = inject(TaskService);
  title = '';
  summary = '';
  dueDate = new Date();

  onCanceld() {
    this.newTaskDone.emit();
  }

  onSubmit() {
    this.tasksService.addNewTask({
      id: `n${this.tasksService.tasks.length}`,
      userId: this.userId,
      name: this.title, 
      summary: this.summary, 
      dueDate: this.dueDate}, );
    this.newTaskDone.emit();
  }
}
