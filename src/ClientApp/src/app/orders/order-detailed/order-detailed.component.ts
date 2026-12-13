import { Component, OnInit, ChangeDetectionStrategy, ChangeDetectorRef } from '@angular/core';
import { OrdersService } from '../orders.service';
import { ActivatedRoute } from '@angular/router';
import { OrderToReturn } from '../../shared/models/order-to-return';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  standalone: false,
  selector: 'app-order-detailed',
  templateUrl: './order-detailed.component.html',
  styleUrls: ['./order-detailed.component.sass']
})
export class OrderDetailedComponent implements OnInit {
  order?: OrderToReturn;
  displayedColumns: string[] = ['product', 'price', 'quantity', 'total'];

  constructor(
    private ordersService: OrdersService,
    private route: ActivatedRoute,
    private cdr: ChangeDetectorRef
  ) {
  }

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
  }}