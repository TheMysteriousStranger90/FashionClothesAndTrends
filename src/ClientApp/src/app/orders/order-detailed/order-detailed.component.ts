import { Component, OnInit, ChangeDetectionStrategy, ChangeDetectorRef, inject } from '@angular/core';
import { OrdersService } from '../orders.service';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MatIcon } from '@angular/material/icon';
import { OrderStatusComponent } from '../order-status.component';
import { PRODUCT_IMAGE_FALLBACK, useFallbackImage } from '../../shop/product-image';
import { OrderToReturn } from '../../shared/models/order-to-return';
import { CurrencyPipe, DatePipe, SlicePipe } from '@angular/common';
import { MatButton } from '@angular/material/button';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-order-detailed',
    templateUrl: './order-detailed.component.html',
    styleUrl: './order-detailed.component.sass',
    imports: [RouterLink, MatButton, MatIcon, OrderStatusComponent, CurrencyPipe, DatePipe, SlicePipe]
})
export class OrderDetailedComponent implements OnInit {
  private ordersService = inject(OrdersService);
  private route = inject(ActivatedRoute);
  private cdr = inject(ChangeDetectorRef);

  order?: OrderToReturn;
  protected readonly fallbackImage = PRODUCT_IMAGE_FALLBACK;
  protected readonly useFallbackImage = useFallbackImage;

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.ordersService.getOrderDetailed(id).subscribe({
        next: order => {
          this.order = order;
          this.cdr.markForCheck();
        }
      });
    }
  }

  /** Exports the order as a PDF. The PDF libraries are loaded on demand, so they cost nothing until used. */
  async saveAsPDF(): Promise<void> {
    const data = document.getElementById('order-details');
    if (!data) return;

    data.classList.add('is-exporting');
    try {
      const [{default: html2canvas}, {default: jsPDF}] = await Promise.all([
        import('html2canvas'),
        import('jspdf')
      ]);
      const canvas = await html2canvas(data, {useCORS: true, scale: 2});
      const imgWidth = 208;
      const imgHeight = canvas.height * imgWidth / canvas.width;
      const pdf = new jsPDF('p', 'mm', 'a4');
      pdf.addImage(canvas.toDataURL('image/png'), 'PNG', 0, 0, imgWidth, imgHeight);
      pdf.save(`order-${this.order?.id ?? 'details'}.pdf`);
    } finally {
      data.classList.remove('is-exporting');
      this.cdr.markForCheck();
    }
  }
}