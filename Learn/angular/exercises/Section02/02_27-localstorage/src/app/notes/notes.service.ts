import { Injectable } from '@angular/core';

import { type Note } from './note.model';

@Injectable({ providedIn: 'root' })
export class NotesService {
  private notes: Note[] = [
    { id: 'n1', text: 'Buy oat milk and bananas', createdAt: '2026-10-10T09:15' },
    { id: 'n2', text: 'Call the dentist before Friday', createdAt: '2026-10-10T14:40' },
  ];

  // TODO Task 3: load the saved notes

  getNotes() {
    return this.notes;
  }

  addNote(text: string) {
    this.notes.unshift({
      id: new Date().getTime().toString(),
      text: text,
      createdAt: new Date().toISOString(),
    });
    // TODO Task 2
  }

  removeNote(id: string) {
    this.notes = this.notes.filter((note) => note.id !== id);
    // TODO Task 2
  }

  // TODO Task 2: a private saveNotes() method
}
