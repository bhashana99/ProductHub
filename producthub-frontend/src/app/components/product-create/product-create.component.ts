import { Component } from '@angular/core';
import { ProductService } from '../../services/product';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, FormGroup } from '@angular/forms';
import { HttpClientModule } from '@angular/common/http';

@Component({
  selector: 'app-product-create',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, HttpClientModule],
  templateUrl: './product-create.component.html',
  styleUrl: './product-create.component.css',
})
export class ProductCreateComponent {
  productForm: FormGroup;

  message = '';
  error = '';

  constructor(private fb: FormBuilder, private productService: ProductService) {
    this.productForm = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(3)]],
      price: [0, [Validators.required, Validators.min(1)]],
      quantity: [0, [Validators.required, Validators.min(1)]],
    });
  }

  get name(){
    return this.productForm.get('name');
  }

  get price(){
    return this.productForm.get('price');
  }

  get quantity(){
    return this.productForm.get('quantity');
  }

  createProduct(){
    this.message = '';
    this.error = '';

    if(this.productForm.invalid){
      this.error = "Please fill the form correctly!";
      return;
    }

    this.productService.createProduct(this.productForm.value).subscribe({
      next: (res)=>{
        this.message = "Product created successfully!";
        console.log("response "+ res);
        this.productForm.reset({ name: '', price: 0, quantity: 0 });
        
      },
      error : (err) => {
        this.error = 'Error creating product: ' + err.message;
      }

    });

   

  }
}
