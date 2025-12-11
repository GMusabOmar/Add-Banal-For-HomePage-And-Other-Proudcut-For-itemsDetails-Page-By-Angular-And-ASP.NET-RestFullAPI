import { Routes } from '@angular/router';
import { HomePage } from './component/home-page/home-page';
import { ItemsPage } from './component/items-page/items-page';
import { ItemsDetails } from './component/items-details/items-details';

export const routes: Routes = [
  {
    path: 'HomePage',
    component: HomePage,
  },
  {
    path: 'Items',
    component: ItemsPage,
  },
  {
    path: 'ItemsDetails/:Id_Item',
    component: ItemsDetails,
  },
  { path: '', redirectTo: 'HomePage', pathMatch: 'full' },
];
