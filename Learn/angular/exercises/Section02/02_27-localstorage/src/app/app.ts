import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { NoteItem } from './notes/note-item/note-item';
import { NotesService } from './notes/notes.service';

@Component({
  imports: [FormsModule, NoteItem],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  private notesService = inject(NotesService);
  enteredText = '';

  get notes() {
    return this.notesService.getNotes();
  }

  onAddNote() {
    if (this.enteredText.trim() === '') {
      return;
    }
    this.notesService.addNote(this.enteredText);
    this.enteredText = '';
  }
}
