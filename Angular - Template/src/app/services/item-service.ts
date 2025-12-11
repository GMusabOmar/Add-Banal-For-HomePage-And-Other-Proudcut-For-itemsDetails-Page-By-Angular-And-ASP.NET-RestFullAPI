import { Injectable } from '@angular/core';
import { IProduct, ISlider } from './general-objects';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class clsItemService {
  constructor(private http: HttpClient) {}
  GetAllData(): Observable<IProduct[]> {
    let APiURL: string = 'http://localhost:5075/api/AngularForAPI/GetAllData';
    return this.http.get<IProduct[]>(APiURL);
  }
  GetDataByID(id: number): Observable<IProduct> {
    let APiURL: string = 'http://localhost:5075/api/AngularForAPI/GetDataByID/' + id;
    return this.http.get<IProduct>(APiURL);
  }
  GetAllSlider(): Observable<ISlider[]> {
    let APiURL: string = 'http://localhost:5075/api/AngularForAPI/GetAllSlider';
    return this.http.get<ISlider[]>(APiURL);
  }
}
