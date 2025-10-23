import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Note, CreateNoteRequest, UpdateNoteRequest } from '../models/note.model';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class NotesService {
  private readonly API_URL = environment.apiUrl;

  constructor(private http: HttpClient) {}

  getNotes(): Observable<Note[]> {
    return this.http.get<Note[]>(`${this.API_URL}/notes`);
  }

  getNote(id: number): Observable<Note> {
    return this.http.get<Note>(`${this.API_URL}/notes/${id}`);
  }

  createNote(request: CreateNoteRequest): Observable<Note> {
    return this.http.post<Note>(`${this.API_URL}/notes`, request);
  }

  updateNote(id: number, request: UpdateNoteRequest): Observable<Note> {
    return this.http.put<Note>(`${this.API_URL}/notes/${id}`, request);
  }

  deleteNote(id: number): Observable<void> {
    return this.http.delete<void>(`${this.API_URL}/notes/${id}`);
  }
}