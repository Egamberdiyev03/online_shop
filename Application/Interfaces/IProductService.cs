using Application.DTOs.Product;
using Application.Extentions;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IProductService
    {
        Task<ResponseModel<ProductDto>> CreateProduct(CreateProductDto dto, int adminId);
        Task<ResponseModel<List<ProductDto>>> GetAll();
        Task<ResponseModel<PagedResult<ProductDto>>> GetPagedProducts(PagedQuery q);
        Task<ResponseModel<ProductDto>> GetById(int id);
        Task<ResponseModel<ProductDto>> UpdateProduct(UpdateProductDto dto);
        Task<bool> Deleteproduct(int id);
        Task<ResponseModel<string>> UploadProductImageAsync(IFormFile file);
    }
}
