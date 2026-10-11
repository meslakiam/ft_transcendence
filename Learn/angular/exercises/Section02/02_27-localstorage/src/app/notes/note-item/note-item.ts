import { Component, Input, inject } from '@angular/core';
import { DatePipe } from '@angular/common';

import { type Note } from '../note.model';
import { NotesService } from '../notes.service';

@Component({
  imports: [DatePipe],
  selector: 'app-note-item',
  styleUrl: './note-item.css',
  templateUrl: './note-item.html',
})
export class NoteItem {
  @Input({ required: true }) note!: Note;
  private notesService = inject(NotesService);

  onDelete() {
    this.notesService.removeNote(this.note.id);
  }
}
