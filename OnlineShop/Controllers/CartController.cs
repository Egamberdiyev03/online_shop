using Application.DTOs.Cart;
using Application.Extentions;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace OnlineShop.Controllers
{
    [Authorize]
    public class CartController : BaseController
    {
        private readonly ICartService _cartService;
        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpPost("Create")]
        public async Task<ResponseModel<CartDto>> CreateCart (CreateCartDto dto)
            => await  _cartService.CreateCartAsync(dto);

        [HttpGet("GetById")]
        public async Task<ResponseModel<CartDto>> GetById (int id)
            => await _cartService.GetCartByIdAsync(id);
        
        [Authorize(Roles = "SuperAdmin,CompanyAdmin")]
        [HttpGet("GetAll")] 
        public async Task<ResponseModel<PagedResult<CartDto>>> Getall ([FromQuery] PagedQuery filter)
            => await _cartService.GetAllCartsAsync(filter);
            
        [Authorize(Roles = "SuperAdmin,CompanyAdmin")]
        [HttpDelete("Delete")]
        public async Task<bool> DeleteCart(int id)
            => await _cartService.DeleteCartAsync(id);
        
        [HttpPost("AddItemtoCart")]
        public async Task<ResponseModel<bool>> AddCartItemAsync(int productId, int quantity)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            return await  _cartService.AddItemToCartAsync(userId, productId, quantity);
        }
        
        [HttpGet("GetByUserIdCart")]
        [HttpGet("GetByCustomerIdCart")]
        public async Task<ResponseModel<CartDto>> GetByUserIdCart()
        {
           var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
           return  await _cartService.GetCartByUserIdAsync(userId);
        }

        [HttpPut("Update")]
        public async Task<ResponseModel<bool>> UpdateCart(int productId, int quantity)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            return await _cartService.UpdateItemQuantityAsync(userId, productId, quantity);
        }

        [HttpDelete("RemoveItemfromCart")]
        public async Task<ResponseModel<bool>> RemoveItemfromCartToProduct(int productId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            return  await _cartService.RemoveItemFromCartAsync(userId, productId);
        }
    }
}
