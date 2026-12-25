import { Component, OnInit, ChangeDetectionStrategy, ChangeDetectorRef, inject } from '@angular/core';
import {ActivatedRoute, RouterLink} from '@angular/router';
import {BasketService} from '../../basket/basket.service';
import {ShopService} from '../shop.service';
import {ClothingItem} from '../../shared/models/clothing-item';
import {take} from 'rxjs';
import {AccountService} from '../../account/account.service';
import {User} from '../../shared/models/user';
import {Rating} from '../../shared/models/rating';
import {RatingService} from '../../shared/rating/rating.service';
import {CommentService} from '../../core/services/comment.service';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import {Comment} from '../../shared/models/comment';
import {LikeService} from '../../core/services/like.service';
import {LikeDislike} from '../../shared/models/like-dislike';
import { DecimalPipe, CurrencyPipe } from '@angular/common';
import { RatingComponent } from '../../shared/rating/rating.component';
import { MatIconButton, MatButton } from '@angular/material/button';
import { MatIcon } from '@angular/material/icon';
import { MatFormField, MatLabel } from '@angular/material/form-field';
import { MatInput } from '@angular/material/input';
import {finalPrice, hasDiscount} from '../pricing';
import {PRODUCT_IMAGE_FALLBACK, useFallbackImage} from '../product-image';

@Component({
    changeDetection: ChangeDetectionStrategy.OnPush,
    selector: 'app-clothing-details',
    templateUrl: './clothing-details.component.html',
    styleUrls: ['./clothing-details.component.sass'],
    imports: [RouterLink, RatingComponent, MatIconButton, MatIcon, MatButton, ReactiveFormsModule, MatFormField, MatLabel, MatInput, DecimalPipe, CurrencyPipe]
})
export class ClothingDetailsComponent implements OnInit {
  protected readonly fallbackImage = PRODUCT_IMAGE_FALLBACK;
  protected readonly useFallbackImage = useFallbackImage;
  private accountService = inject(AccountService);
  private ratingService = inject(RatingService);
  private shopService = inject(ShopService);
  private activatedRoute = inject(ActivatedRoute);
  private basketService = inject(BasketService);
  private commentService = inject(CommentService);
  private likeService = inject(LikeService);
  private fb = inject(FormBuilder);
  private cdr = inject(ChangeDetectorRef);

  product?: ClothingItem;
  quantity = 1;
  quantityInBasket = 0;
  user?: User;

  averageRating: number | undefined;
  userRating: number | undefined;

  commentForm: FormGroup;
  comments: Comment[] = [];

  constructor() {

    const user = this.accountService.currentUser();
    if (user) this.user = user;

    this.commentForm = this.fb.group({
      text: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    this.loadProduct();
    this.loadComments();
    this.loadRatings()
  }

  loadProduct() {
    const id = this.activatedRoute.snapshot.paramMap.get('id');
    if (id) {
      this.shopService.getClothing(id).subscribe({
        next: product => {
          this.product = product;
          const basket = this.basketService.basket();
          const item = basket?.items.find(x => x.id === id);
              if (item) {
                this.quantity = item.quantity;
                this.quantityInBasket = item.quantity;
              }
          this.loadRatings();
          this.cdr.markForCheck();
        }
      });
    }
  }

  incrementQuantity() {
    this.quantity++;
  }

  decrementQuantity() {
    if (this.quantity > 1) {
      this.quantity--;
    }
  }

  updateBasket() {
    if (!this.accountService.ensureSignedIn('Sign in to start your basket.')) return;

    if (this.product) {
      if (this.quantity > this.quantityInBasket) {
        const itemsToAdd = this.quantity - this.quantityInBasket;
        this.quantityInBasket += itemsToAdd;
        this.basketService.addItemToBasket(this.product, itemsToAdd);
      } else {
        const itemsToRemove = this.quantityInBasket - this.quantity;
        this.quantityInBasket -= itemsToRemove;
        this.basketService.removeItemFromBasket(this.product.id, itemsToRemove);
      }
    }
  }

  get hasDiscount(): boolean {
    return !!this.product && hasDiscount(this.product);
  }

  get finalPrice(): number {
    return this.product ? finalPrice(this.product) : 0;
  }

  isOwnComment(comment: Comment): boolean {
    return !!this.user && comment.userId === this.user.id;
  }

  get buttonText() {
    return this.quantityInBasket === 0 ? 'Add to basket' : 'Update basket';
  }

  loadRatings() {
    const id = this.activatedRoute.snapshot.paramMap.get('id');
    if (!id) {
      console.error('Product ID is undefined');
      return;
    }

    this.ratingService.getAverageRating(id).subscribe({
      next: averageRating => {
        this.averageRating = averageRating;
        this.cdr.markForCheck();
      }
    });

    if (this.user) {
      this.ratingService.getUserRating(this.user.id, id).subscribe({
        next: userRating => {
          this.userRating = userRating ? userRating.score : undefined;
          this.cdr.markForCheck();
        }
      });
    }
  }

  onRating(rating: number) {
    if (this.product && this.user) {
      const newRating: Rating = {
        userId: this.user.id,
        username: this.user.username,
        clothingItemId: this.product.id,
        score: rating
      };

      this.ratingService.addRating(newRating).subscribe({
        next: () => {
          this.loadRatings();
        },
        error: error => console.error('Error adding/updating rating:', error)
      });
    }
  }

  loadComments(): void {
    const id = this.activatedRoute.snapshot.paramMap.get('id');
    if (id) {
      this.commentService.getCommentsForClothingItem(id).subscribe(
        (comments) => {
          this.comments = comments;
          this.comments.forEach(comment => {
            this.likeService.getLikesCount(comment.id).subscribe({
              next: (count) => {
                comment.likesCount = count;
                this.cdr.markForCheck();
              },
              error: (error) => console.error('Error fetching likes count', error)
            });
            this.likeService.getDislikesCount(comment.id).subscribe({
              next: (count) => {
                comment.dislikesCount = count;
                this.cdr.markForCheck();
              },
              error: (error) => console.error('Error fetching dislikes count', error)
            });
          });
          this.cdr.markForCheck();
        },
        (error) => {
          console.error('Error fetching comments', error);
        }
      );
    }
  }

  addComment(): void {
    if (!this.commentForm.valid || !this.product || !this.user) {
      return;
    }

    const comment = {
      text: this.commentForm.value.text,
      clothingItemId: this.product.id,
      userId: this.user.id,
      username: this.user.username
    };

    this.commentForm.reset();

    this.commentService.addComment(comment).subscribe(
      (c) => {
        this.loadComments();
        this.cdr.markForCheck();
      },
      (error) => {
        console.error('Error adding comment', error);
      }
    );
  }

  removeComment(commentId: string): void {
    const id = this.activatedRoute.snapshot.paramMap.get('id');
    if (!id) {
      console.error('Product ID is undefined');
      return;
    }

    this.commentService.removeComment(commentId).subscribe(
      () => {
        this.commentService.getCommentsForClothingItem(id).subscribe(
          (comments) => {
            this.comments = comments;
            this.comments.reverse();
            this.loadComments();
            this.cdr.markForCheck();
          },
          (error) => {
            console.error('Error fetching comments', error);
          }
        );
      },
      (error) => {
        console.error('Error removing comment', error);
      }
    );
  }

  likeComment(commentId: string): void {
    if (this.user) {
      const likeDislike: LikeDislike = {
        isLike: true,
        commentId: commentId,
        userId: this.user.id,
        username: this.user?.username
      };

      this.likeService.addLikeDislike(likeDislike).subscribe({
        next: () => {
          this.loadComments();
        },
        error: error => console.error('Error liking comment', error)
      });
    }
  }

  dislikeComment(commentId: string): void {
    if (this.user) {
      const likeDislike: LikeDislike = {
        isLike: false,
        commentId: commentId,
        userId: this.user.id,
        username: this.user?.username
      };

      this.likeService.addLikeDislike(likeDislike).subscribe({
        next: () => {
          this.loadComments();
        },
        error: error => console.error('Error disliking comment', error)
      });
    }
  }
}
