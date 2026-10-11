import { Component } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-habit-list',
  styleUrl: './habit-list.css',
  templateUrl: './habit-list.html',
})
export class HabitList {
  habits = [
    { id: 'h1', name: 'Drink 2 L of water', done: false },
    { id: 'h2', name: 'Read 20 pages', done: true },
    { id: 'h3', name: 'Walk 30 minutes', done: false },
    { id: 'h4', name: 'No phone after 22:00', done: false },
  ];

  get doneCount() {
    return this.habits.filter((habit) => habit.done).length;
  }

  onToggle(id: string) {
    const habit = this.habits.find((habit) => habit.id === id);
    if (habit) {
      habit.done = !habit.done;
    }
  }
}
