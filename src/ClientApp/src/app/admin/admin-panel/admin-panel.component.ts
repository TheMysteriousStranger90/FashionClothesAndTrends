import { Component , ChangeDetectionStrategy} from '@angular/core';
import { MatCard, MatCardContent } from '@angular/material/card';
import { MatButton } from '@angular/material/button';
import { RouterLink } from '@angular/router';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-admin-panel',
    templateUrl: './admin-panel.component.html',
    styleUrls: ['./admin-panel.component.sass'],
    imports: [MatCard, MatCardContent, MatButton, RouterLink]
})
export class AdminPanelComponent {

}
