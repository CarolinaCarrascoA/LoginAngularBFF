import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { NotesService } from '../../services/note.service';
import { Note, CreateNoteRequest, UpdateNoteRequest } from '../../models/note.model';
import { User } from '../../models/auth.model';

@Component({
  selector: 'app-notes',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './notes.component.html',
  styleUrl: './notes.component.css'
})
export class NotesComponent implements OnInit {
  notes: Note[] = [];
  currentUser: User | null = null;
  isLoading = false;
  isCreatingNote = false;
  editingNoteId: number | null = null;
  
  // Form data
  newNote: CreateNoteRequest = { title: '', content: '' };
  editNote: UpdateNoteRequest = { title: '', content: '' };
  
  constructor(
    private authService: AuthService,
    private notesService: NotesService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.currentUser = this.authService.getCurrentUser();
    if (!this.currentUser) {
      this.router.navigate(['/login']);
      return;
    }
    this.loadNotes();
  }

  loadNotes(): void {
    this.isLoading = true;
    this.notesService.getNotes().subscribe({
      next: (notes) => {
        this.notes = notes;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error al cargar notas:', error);
        this.isLoading = false;
        if (error.status === 401) {
          this.logout();
        }
      }
    });
  }

  createNote(): void {
    if (!this.newNote.title.trim() || !this.newNote.content.trim()) return;
    
    this.notesService.createNote(this.newNote).subscribe({
      next: (note) => {
        this.notes.unshift(note);
        this.newNote = { title: '', content: '' };
        this.isCreatingNote = false;
      },
      error: (error) => {
        console.error('Error al crear nota:', error);
        if (error.status === 401) {
          this.logout();
        }
      }
    });
  }

  startEdit(note: Note): void {
    this.editingNoteId = note.id;
    this.editNote = { title: note.title, content: note.content };
  }

  cancelEdit(): void {
    this.editingNoteId = null;
    this.editNote = { title: '', content: '' };
  }

  updateNote(noteId: number): void {
    if (!this.editNote.title.trim() || !this.editNote.content.trim()) return;
    
    this.notesService.updateNote(noteId, this.editNote).subscribe({
      next: (updatedNote) => {
        const index = this.notes.findIndex(n => n.id === noteId);
        if (index !== -1) {
          this.notes[index] = updatedNote;
        }
        this.cancelEdit();
      },
      error: (error) => {
        console.error('Error al actualizar nota:', error);
        if (error.status === 401) {
          this.logout();
        }
      }
    });
  }

  deleteNote(noteId: number): void {
    if (confirm('¿Estás seguro de que quieres eliminar esta nota?')) {
      this.notesService.deleteNote(noteId).subscribe({
        next: () => {
          this.notes = this.notes.filter(n => n.id !== noteId);
        },
        error: (error) => {
          console.error('Error al eliminar nota:', error);
          if (error.status === 401) {
            this.logout();
          }
        }
      });
    }
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  formatDate(dateString: string): string {
    const date = new Date(dateString);
    return date.toLocaleDateString('es-ES', {
      year: 'numeric',
      month: 'short',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    });
  }

  toggleCreateNote(): void {
    this.isCreatingNote = !this.isCreatingNote;
    if (!this.isCreatingNote) {
      this.newNote = { title: '', content: '' };
    }
  }
}