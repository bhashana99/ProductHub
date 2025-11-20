import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ProductService } from '../../services/product';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'app-update-product',
  imports: [CommonModule,ReactiveFormsModule],
  templateUrl: './update-product.component.html',
  styleUrl: './update-product.component.css',
})
export class UpdateProductComponent {
form!: FormGroup;
  productId!: number;

  constructor(
    private fb: FormBuilder,
    private productService: ProductService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    
    this.productId = Number(this.route.snapshot.paramMap.get('id'));

    this.form = this.fb.group({
      name: ['', Validators.required],
      price: [0, [Validators.required, Validators.min(0)]],
      quantity: [0, [Validators.required, Validators.min(0)]],
    });

  
    this.productService.getProductById(this.productId).subscribe({
      next: (product) => this.form.patchValue(product),
      error: (err) => console.error(err),
    });
  }

  submit(): void {
    if (this.form.invalid) return;

    this.productService.updateProduct(this.productId, this.form.value).subscribe({
      next: (updated) => {
        alert('Product updated successfully!');
        this.router.navigate(['/products']); // redirect to product list
      },
      error: (err) => {
        console.error(err);
        alert('Failed to update product.');
      },
    });
  }
}
