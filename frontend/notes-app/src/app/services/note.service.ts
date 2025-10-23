import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Note, CreateNoteRequest, UpdateNoteRequest } from '../models/note.model';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class NotesService {
  private readonly API_URL = `${environment.apiUrl}/notes`;

  constructor(private http: HttpClient) {}

  getNotes(): Observable<Note[]> {
    return this.http.get<Note[]>(this.API_URL);
  }

  getNote(id: number): Observable<Note> {
    return this.http.get<Note>(`${this.API_URL}/${id}`);
  }

  createNote(note: CreateNoteRequest): Observable<Note> {
    return this.http.post<Note>(this.API_URL, note);
  }

  updateNote(id: number, note: UpdateNoteRequest): Observable<Note> {
    return this.http.put<Note>(`${this.API_URL}/${id}`, note);
  }

  deleteNote(id: number): Observable<void> {
    return this.http.delete<void>(`${this.API_URL}/${id}`);
  }
}