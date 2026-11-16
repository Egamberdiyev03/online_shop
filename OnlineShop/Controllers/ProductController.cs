using Application.DTOs.Product;
using Application.Extentions;
using Application.Interfaces;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Security.Claims;

namespace OnlineShop.Controllers
{
    public class ProductController : BaseController
    {
        private readonly IProductService _service;
        public ProductController(IProductService service)
        {
            _service = service;
        }

        [Authorize(Roles = "SuperAdmin,CompanyAdmin,BranchManager")]
        [HttpPost("Create")]
        public async Task<ResponseModel<ProductDto>> CreateProduct([FromForm] CreateProductDto dto)
        {
            var adminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            return await _service.CreateProduct(dto,adminId);
        }

        [HttpGet("GetById")]
        public async Task<ResponseModel<ProductDto>> GetProductById(int id)
             => await _service.GetById(id);

        [HttpGet("GetAll")]
        public async Task<ResponseModel<List<ProductDto>>> GetAllProduct()
             => await _service.GetAll();

        [HttpGet("GetPaged")]
        public async Task<ResponseModel<PagedResult<ProductDto>>> GetPagedProducts([FromQuery] PagedQuery q)
             => await _service.GetPagedProducts(q);

        [Authorize(Roles = "SuperAdmin,CompanyAdmin,BranchManager")]
        [HttpPut("Update")]
        public async Task<ResponseModel<ProductDto>> UpdateProduct(UpdateProductDto dto)
             => await _service.UpdateProduct(dto);

        [Authorize(Roles = "SuperAdmin,CompanyAdmin,BranchManager")]
        [HttpDelete("Delete")]
        public async Task<bool> DeleteProduct(int id)
             => await _service.Deleteproduct(id);
    }

}