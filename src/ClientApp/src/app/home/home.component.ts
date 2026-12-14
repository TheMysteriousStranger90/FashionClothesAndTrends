import {ChangeDetectionStrategy, Component} from '@angular/core';
import {RouterLink} from '@angular/router';
import {MatButton} from '@angular/material/button';
import {Category, Gender} from '../shared/models/clothing-params';

@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrl: './home.component.sass',
  imports: [RouterLink, MatButton]
})
export class HomeComponent {
  protected readonly genders = [
    {label: 'Women', value: Gender.Female},
    {label: 'Men', value: Gender.Male},
    {label: 'Kids', value: Gender.Kids}
  ];
  protected readonly categories = Object.values(Category);
}