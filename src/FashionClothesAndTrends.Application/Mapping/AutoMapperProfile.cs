using AutoMapper;
using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Extensions;
using FashionClothesAndTrends.Application.Helpers;
using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.Domain.Entities.Enums;
using FashionClothesAndTrends.Domain.Entities.OrderAggregate;

namespace FashionClothesAndTrends.Application.Mapping;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<User, LoginDto>().ReverseMap();
        CreateMap<User, RegisterDto>().ReverseMap();

        CreateMap<User, UserDto>()
            .ForMember(dest => dest.PhotoUrl,
                opt => opt.MapFrom(src =>
                    src.UserPhotos.Where(x => x.IsMain).Select(x => x.Url).FirstOrDefault() ?? string.Empty))
            .ForMember(dest => dest.Age,
                opt => opt.MapFrom(src => src.DateOfBirth.CalcuateAge()));

        CreateMap<UserPhoto, UserPhotoDto>();
        CreateMap<UserPhotoDto, UserPhoto>();

        CreateMap<ClothingItem, ClothingItemDto>()
            .ForMember(dest => dest.PictureUrl,
                opt => opt.MapFrom(src =>
                    src.ClothingItemPhotos.Where(x => x.IsMain).Select(x => x.Url).FirstOrDefault() ?? string.Empty))
            .ForMember(dest => dest.Brand,
                opt => opt.MapFrom(src => src.ClothingBrand.Name));

        CreateMap<CreateClothingItemDto, ClothingItem>()
            .ForMember(dest => dest.ClothingBrandId, opt => opt.Ignore())
            .ForMember(dest => dest.ClothingItemPhotos, opt => opt.Ignore())
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => Enum.Parse<Gender>(src.Gender, true)))
            .ForMember(dest => dest.Size, opt => opt.MapFrom(src => Enum.Parse<Size>(src.Size, true)))
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => Enum.Parse<Category>(src.Category, true)));

        CreateMap<ClothingItemPhoto, ClothingItemPhotoDto>();
        CreateMap<ClothingItemPhotoDto, ClothingItemPhoto>();

        // A saved address has no recipient of its own: it belongs to the account, so the owner's name fills it in.
        CreateMap<ShippingAddress, AddressDto>()
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.User.FirstName))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.User.LastName));
        // Not ReverseMap(): it would write the typed name back into the user's profile.
        CreateMap<AddressDto, ShippingAddress>();
        CreateMap<AddressDto, AddressAggregate>();
        CreateMap<CustomerBasketDto, CustomerBasket>();

        CreateMap<BasketItemDto, BasketItem>()
            .ForMember(dest => dest.Discount, opt => opt.MapFrom(src => src.Discount));

        CreateMap<Order, OrderToReturnDto>()
            .ForMember(d => d.DeliveryMethod, o => o.MapFrom(s => s.DeliveryMethod.ShortName))
            .ForMember(d => d.ShippingPrice, o => o.MapFrom(s => s.DeliveryMethod.Price));

        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(d => d.ClothingItemId, o => o.MapFrom(s => s.ItemOrdered.ClothingItemId))
            .ForMember(d => d.ClothingItemName, o => o.MapFrom(s => s.ItemOrdered.ClothingItemName))
            .ForMember(d => d.PictureUrl, o => o.MapFrom(s => s.ItemOrdered.MainPictureUrl));

        CreateMap<Comment, CommentDto>()
            .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.User.UserName));

        CreateMap<CommentDto, Comment>()
            .ForMember(dest => dest.User, opt => opt.Ignore())
            .ForMember(dest => dest.ClothingItem, opt => opt.Ignore())
            .ForMember(dest => dest.LikesDislikes, opt => opt.Ignore());

        CreateMap<LikeDislike, LikeDislikeDto>()
            .ForPath(dest => dest.Username, opt => opt.MapFrom(src => src.User.UserName));

        CreateMap<LikeDislikeDto, LikeDislike>()
            .ForMember(dest => dest.User, opt => opt.Ignore())
            .ForMember(dest => dest.Comment, opt => opt.Ignore());

        CreateMap<FavoriteItem, FavoriteItemDto>()
            .ForMember(dest => dest.ClothingItemDto, opt => opt.MapFrom(src => src.ClothingItem))
            .ForMember(dest => dest.UserDto, opt => opt.MapFrom(src => src.User))
            .ForMember(dest => dest.ClothingItemDtoId, opt => opt.MapFrom(src => src.ClothingItemId))
            .ForMember(dest => dest.UserDtoId, opt => opt.MapFrom(src => src.UserId))
            .ReverseMap();

        CreateMap<Notification, NotificationDto>().ReverseMap();

        CreateMap<Rating, RatingDto>()
            .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.User.UserName))
            .ReverseMap();

        CreateMap<Wishlist, WishlistDto>()
            .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.User.UserName))
            .ReverseMap();

        CreateMap<WishlistItem, WishlistItemDto>()
            .ForMember(dest => dest.ClothingItemName, opt => opt.MapFrom(src => src.ClothingItem.Name))
            .ForMember(dest => dest.PictureUrl,
                opt => opt.MapFrom(src =>
                    src.ClothingItem.ClothingItemPhotos.Where(x => x.IsMain).Select(x => x.Url).FirstOrDefault() ??
                    string.Empty))
            .ReverseMap();

        CreateMap<DateTime, DateTime>().ConvertUsing(d => DateTime.SpecifyKind(d, DateTimeKind.Utc));
        CreateMap<DateTime?, DateTime?>()
            .ConvertUsing(d => d.HasValue ? DateTime.SpecifyKind(d.Value, DateTimeKind.Utc) : null);

        CreateMap<ClothingBrand, ClothingBrandDto>().ReverseMap();
        CreateMap<ClothingBrand, CreateClothingBrandDto>().ReverseMap();

        CreateMap<AddressDto, AddressAggregate>().ReverseMap();

        CreateMap<OrderHistory, OrderHistoryDto>().ReverseMap();
        // Payment changes the order, not its history entry, so the current status is read from the order.
        CreateMap<OrderHistory, OrderHistoryToReturnDto>()
            .ForMember(dest => dest.Status,
                opt => opt.MapFrom(src => (src.Order != null ? src.Order.Status : src.Status).ToString()));
        CreateMap<OrderItemHistory, OrderItemHistoryDto>().ReverseMap();

        CreateMap<CreateCouponDto, Coupon>();
        CreateMap<Coupon, CouponDto>().ReverseMap();
    }
}
