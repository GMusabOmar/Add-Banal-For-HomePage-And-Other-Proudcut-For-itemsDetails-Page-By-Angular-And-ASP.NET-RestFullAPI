import { Component, OnInit } from '@angular/core';
import { Header } from '../header/header';
import { IProduct } from '../../services/general-objects';
import { clsItemService } from '../../services/item-service';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Observable, map } from 'rxjs';
import { CommonModule } from '@angular/common';
import { CurrencyPipe } from '@angular/common';

@Component({
  selector: 'app-items-details',
  imports: [Header, CommonModule, CurrencyPipe, RouterLink],
  templateUrl: './items-details.html',
  styleUrl: './items-details.css',
  standalone: true,
})
export class ItemsDetails implements OnInit {
  constructor(private service: clsItemService, private route: ActivatedRoute) {}
  id!: number;
  item?: IProduct;
  otheritems?: Observable<IProduct[]>;
  ngOnInit(): void {
    this.route.paramMap.subscribe((parameterFromUrl) => {
      this.id = +parameterFromUrl.get('Id_Item')!;
      this.service.GetDataByID(this.id).subscribe((data) => (this.item = data));
      this.otheritems = this.service.GetAllData();
    });
  }
}
