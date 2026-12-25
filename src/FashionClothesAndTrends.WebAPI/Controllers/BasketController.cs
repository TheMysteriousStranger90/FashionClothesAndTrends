using AutoMapper;
using FashionClothesAndTrends.Application.DTOs;
using FashionClothesAndTrends.Application.Services.Interfaces;
using FashionClothesAndTrends.Domain.Entities;
using FashionClothesAndTrends.WebAPI.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FashionClothesAndTrends.WebAPI.Controllers;

[Authorize]
public class BasketController : BaseApiController
{
    private readonly IBasketService _basketService;
    private readonly IMapper _mapper;

    public BasketController(IBasketService basketService, IMapper mapper)
    {
        _mapper = mapper;
        _basketService = basketService;
    }

    [HttpGet]
    public async Task<ActionResult<CustomerBasket>> GetBasketById(string id, CancellationToken cancellationToken)
    {
        var basket = await _basketService.GetBasketAsync(User.GetUserId(), id, cancellationToken);
        return Ok(basket ?? new CustomerBasket(id));
    }

    [HttpPost]
    public async Task<ActionResult<CustomerBasket>> UpdateBasket(CustomerBasketDto basket,
        CancellationToken cancellationToken)
    {
        var customerBasket = _mapper.Map<CustomerBasket>(basket);
        return Ok(await _basketService.UpdateBasketAsync(User.GetUserId(), customerBasket, cancellationToken));
    }

    [HttpDelete]
    public async Task<ActionResult> DeleteBasketAsync(string id, CancellationToken cancellationToken)
    {
        await _basketService.DeleteBasketAsync(User.GetUserId(), id, cancellationToken);
        return NoContent();
    }
}
