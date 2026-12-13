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
    public async Task<ActionResult<CustomerBasket>> GetBasketById(string id)
    {
        var basket = await _basketService.GetBasketAsync(User.GetUserId(), id);
        return Ok(basket ?? new CustomerBasket(id));
    }

    [HttpPost]
    public async Task<ActionResult<CustomerBasket>> UpdateBasket(CustomerBasketDto basket)
    {
        var customerBasket = _mapper.Map<CustomerBasket>(basket);
        return Ok(await _basketService.UpdateBasketAsync(User.GetUserId(), customerBasket));
    }

    [HttpDelete]
    public async Task<ActionResult> DeleteBasketAsync(string id)
    {
        await _basketService.DeleteBasketAsync(User.GetUserId(), id);
        return NoContent();
    }
}
