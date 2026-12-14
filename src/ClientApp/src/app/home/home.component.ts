import { Component , ChangeDetectionStrategy} from '@angular/core';
import { MatCard, MatCardImage } from '@angular/material/card';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-home',
    templateUrl: './home.component.html',
    styleUrls: ['./home.component.sass'],
    imports: [MatCard, MatCardImage]
})
export class HomeComponent {

}
