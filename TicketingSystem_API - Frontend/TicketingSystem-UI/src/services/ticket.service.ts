import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { DisplayTicket, EditTicket, TicketDetails, CreateTicket, TicketStats } from '../models/ticket';
import { map, Observable } from 'rxjs';
import { environment } from '../environments/environment.development';


@Injectable({
  providedIn: 'root'
})
export class TicketService {
  private apiUrl = environment.apiUrl;

  constructor(private httpClient:HttpClient) { }

  public GetAllTickets() : Observable<DisplayTicket[]> {
    return this.httpClient.get<DisplayTicket[]>(this.apiUrl);
  }

  public GetTicketById(id: number): Observable<EditTicket> {
    const token = localStorage.getItem('token');
    const headers = {
      Authorization: `Bearer ${token}`
    };

    return this.httpClient.get<EditTicket>(
      `${this.apiUrl}/${id}`,
      { headers }
    );
  }

  GetTicketDetails(id: number): Observable<TicketDetails> {
    const token = localStorage.getItem('token');

    const headers = {
      Authorization: `Bearer ${token}`
    };

    return this.httpClient.get<TicketDetails>(
      `${this.apiUrl}/Details/${id}`,
      { headers }
    );
  }

  public create(ticket: CreateTicket, file?: File): Observable<{message: string}> {
    const formData = new FormData();
    formData.append('title', ticket.title);
    formData.append('description', ticket.description);

    if (file) {
      formData.append('attachment', file);
    }

    
    const token = localStorage.getItem('token');
    const headers = new HttpHeaders({
      'Authorization': `Bearer ${token}`
    });

    return this.httpClient.post<{message: string}>(this.apiUrl, formData, { headers });
  }

  public update(ticket: EditTicket) : Observable<{message: string}> {
    const token = localStorage.getItem('token');
    const headers = new HttpHeaders({
      'Authorization': `Bearer ${token}`
    });

    return this.httpClient.put<{message: string}>(`${this.apiUrl}/${ticket.ticketId}`, ticket, { headers });
  }

  public delete(id: number): Observable<{message: string}> {
  const token = localStorage.getItem('token');  
  const headers = new HttpHeaders({
    'Authorization': `Bearer ${token}`
  });

  return this.httpClient.delete<{message: string}>(`${this.apiUrl}/${id}`, { headers });
}


public search(title?: string, status?: number | null, priority?: number | null): Observable<DisplayTicket[]> {
  let params = new HttpParams();
  if (title) params = params.set('title', title);
  if (status !== null && status !== undefined) params = params.set('status', status.toString());
  if (priority !== null && priority !== undefined) params = params.set('priority', priority.toString());

  const token = localStorage.getItem('token');
  const headers = {
    Authorization: `Bearer ${token}`
  };

  return this.httpClient.get<DisplayTicket[]>(`${this.apiUrl}/Search`, { params, headers });
}

  // getPaged(pageNumber: number, pageSize: number) : Observable<DisplayTicket[]>{
    
  //   const token = localStorage.getItem('token');
  //   const headers = new HttpHeaders({
  //     'Authorization': `Bearer ${token}`
  //   });

  //   return this.httpClient.get<DisplayTicket[]>(`${this.apiUrl}?pageNumber=${pageNumber}&pageSize=${pageSize}`, { headers });
  // }
  getPaged(pageNumber: number, pageSize: number) : Observable<{ items: DisplayTicket[], totalCount: number }> {
    const token = localStorage.getItem('token');
    const headers = new HttpHeaders({
      'Authorization': `Bearer ${token}`
    });

    return this.httpClient.get<{ items: DisplayTicket[], totalCount: number }>(
      `${this.apiUrl}/Paged?pageNumber=${pageNumber}&pageSize=${pageSize}`,
      { headers }
    );
  }
  getStats() : Observable<TicketStats>{

    const token = localStorage.getItem('token');
    const headers = new HttpHeaders({
      'Authorization': `Bearer ${token}`
    });
    return this.httpClient.get<TicketStats>(`${this.apiUrl}/Dashboard/Stats` , {headers});
  }




  searchPaged(title?: string,status?: number | null,priority?: number | null,pageNumber: number = 1,pageSize: number = 10,role: string = 'User'): Observable<{ items: DisplayTicket[], totalCount: number }> {
    let params = new HttpParams()
      .set('pageNumber', pageNumber.toString())
      .set('pageSize', pageSize.toString());

    if (title) params = params.set('title', title);
    if (status !== null && status !== undefined) params = params.set('status', status.toString());
    if (priority !== null && priority !== undefined) params = params.set('priority', priority.toString());

    const token = localStorage.getItem('token');
    const headers = new HttpHeaders({ 'Authorization': `Bearer ${token}` });

    const url = role === 'Admin' ? `${this.apiUrl}/Search/Admin` : `${this.apiUrl}/Search/User/SearchPaged`;

    return this.httpClient.get<{ items: DisplayTicket[], totalCount: number }>(url, { params, headers });
  }
}
