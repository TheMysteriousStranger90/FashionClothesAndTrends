import {ChangeDetectionStrategy, Component, computed, input, output, signal} from '@angular/core';
import {MatIcon} from '@angular/material/icon';

/** Star rating: shows the saved score, previews on hover/focus and emits the clicked score. */
@Component({
  changeDetection: ChangeDetectionStrategy.OnPush,
  selector: 'app-rating',
  templateUrl: './rating.component.html',
  styleUrls: ['./rating.component.sass'],
  imports: [MatIcon]
})
export class RatingComponent {
  readonly maxRating = input(5);
  readonly selectedRate = input(0);
  readonly onRating = output<number>();

  private readonly hoveredRate = signal<number | null>(null);
  private readonly chosenRate = signal<number | null>(null);

  readonly stars = computed(() => Array.from({length: this.maxRating()}, (_, index) => index));
  readonly shownRate = computed(() => this.hoveredRate() ?? this.chosenRate() ?? this.selectedRate());

  preview(index: number | null): void {
    this.hoveredRate.set(index === null ? null : index + 1);
  }

  rate(index: number): void {
    this.chosenRate.set(index + 1);
    this.onRating.emit(index + 1);
  }
}