import {TestBed} from '@angular/core/testing';
import {HttpTestingController} from '@angular/common/http/testing';
import {testProviders} from '../../testing/test-providers';
import {CreateBrand} from '../shared/models/create-brand';
import {CreateClothingItem} from '../shared/models/create-clothing-item';
import {ShopService} from './shop.service';

describe('ShopService', () => {
  let service: ShopService;
  let backend: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({providers: [...testProviders]});
    service = TestBed.inject(ShopService);
    backend = TestBed.inject(HttpTestingController);
  });

  afterEach(() => backend.verify());

  const page = (count: number) => ({pageIndex: 1, pageSize: 6, count, data: []});

  it('keeps the brands after the first request', () => {
    service.getBrands().subscribe();
    backend.expectOne(r => r.url.endsWith('clothing/brands')).flush([{id: 'b1', name: 'Dior', description: ''}]);

    service.getBrands().subscribe();

    backend.expectNone(r => r.url.endsWith('clothing/brands'));
  });

  it('asks for the brands again once a brand was added', () => {
    service.getBrands().subscribe();
    backend.expectOne(r => r.method === 'GET').flush([{id: 'b1', name: 'Dior', description: ''}]);
    service.addClothingBrand({} as CreateBrand).subscribe();
    backend.expectOne(r => r.method === 'POST').flush(null);

    let names: string[] = [];
    service.getBrands().subscribe(brands => names = brands.map(brand => brand.name));
    backend.expectOne(r => r.method === 'GET').flush([{id: 'b1', name: 'Dior', description: ''}, {id: 'b2', name: 'New', description: ''}]);

    expect(names).toEqual(['Dior', 'New']);
  });

  it.each([
    ['added', () => service.addClothingItem({} as CreateClothingItem)],
    ['removed', () => service.removeClothingItem('p1')]
  ])('asks for the catalog again once a product was %s', (_, change) => {
    service.getClothingItems().subscribe();
    backend.expectOne(r => r.method === 'GET').flush(page(6));
    change().subscribe();
    backend.expectOne(r => r.method !== 'GET').flush(null);

    let count = 0;
    service.getClothingItems().subscribe(result => count = result.count);
    backend.expectOne(r => r.method === 'GET').flush(page(7));

    expect(count).toBe(7);
  });
});
