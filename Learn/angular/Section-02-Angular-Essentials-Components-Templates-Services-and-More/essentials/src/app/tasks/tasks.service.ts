import { Injectable } from "@angular/core";
import { NewTaskModel, TaskModel } from "../task/task.model";

@Injectable({providedIn: "root"})
export class TaskService {
    tasks: TaskModel[] = [
        {
          id: 't1',
          userId: 'u1',
          name: 'Master Angular',
          summary: 'Learn all the basics and advanced topics of Angular.',
          dueDate: new Date(2026, 10, 17)
        },
        {
          id: 't2',
          userId: 'u3',
          name: 'Build a prototype',
          summary: 'Create a working prototype of the application.',
          dueDate: new Date(2026, 10, 21)
        },
        {
          id: 't3',
          userId: 'u3',
          name: 'Prepare issue template',
          summary: 'Prepare and describe an issue template which will help with project management.',
          dueDate: new Date(2026, 10, 25)
        },
        {
          id: 't4',
          userId: 'u2',
          name: 'Write unit tests',
          summary: 'Add tests for the main components and services.',
          dueDate: new Date(2026, 11, 2)
        },
        {
          id: 't5',
          userId: 'u5',
          name: 'Deploy the app',
          summary: 'Build the app for production and publish it online.',
          dueDate: new Date(2026, 11, 10)
        },
    ];

    constructor() {
        const tasks = localStorage.getItem("tasks");
        if (tasks) {
            this.tasks = JSON.parse(tasks);
        }
    }

    getUserTasks(userID: string) {
        return this.tasks.filter(t => t.userId === userID);
    }

    addNewTask(newTask: TaskModel) {
        this.tasks.push(newTask);
        this.saveTask();
    }

    deleteTaskById(taskId: string) {
        const idx = this.tasks.findIndex(t => t.id === taskId);
        this.tasks.splice(idx, 2);
        this.saveTask();
    }

    saveTask() {
        localStorage.setItem("tasks", JSON.stringify(this.tasks));
    }
}