import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Product } from '../models/product.model';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class ProductService {
  
  private apiUrl = 'https://localhost:7044/api/Product';

  constructor (private http: HttpClient){}


  createProduct(product : Product): Observable<any>{
    return this.http.post(`${this.apiUrl}`, product);
  }

  getAllProducts():Observable<Product[]>{
    return this.http.get<Product[]>(this.apiUrl);
  }

 updateProduct(id: number, product: Partial<Product>): Observable<Product> {
   
    const body = { ...product, id };
    return this.http.put<Product>(`${this.apiUrl}/${id}`, body);
  }

  

}
