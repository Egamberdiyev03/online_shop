using Application.DTOs.Product;
using Application.Extentions;
using Application.Interfaces;
using Application.Interfaces.RedisCache;
using Application.RedisCacheSettings;
using AutoMapper;
using AutoMapper.Configuration.Annotations;
using DataAccess.Filter;
using DataAccess.Repositories;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IRepository<Product> _productRepository;
        private readonly ICacheService _cache;
        private readonly CacheSettings _cacheSettings;
        private readonly IMapper _mapper;

        public ProductService(IRepository<Product> productRepository, ICacheService cache, IOptions<CacheSettings> cacheOptions, IMapper mapper)
        {
            _productRepository = productRepository;
            _cache = cache;
            _cacheSettings = cacheOptions.Value;
            _mapper = mapper;
        }

        public async Task<ResponseModel<ProductDto>> CreateProduct (CreateProductDto dto,int adminId)
        {
            string? imageUrl = null;

            if (dto.Image != null)
            {
                var upload = await UploadProductImageAsync(dto.Image); 
                if (upload.StatusCode != HttpStatusCode.OK)
                    return new(upload.Message, upload.StatusCode);

                imageUrl = upload.result;
            }

            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description ?? string.Empty,
                Price = dto.Price,
                CategoryId = dto.CategoryId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy=adminId,
                Image = imageUrl,
                Quantity = dto.Quantity,
                CompanyBranchId = dto.CompanyBranchid
            };

            await _productRepository.AddAsync(product);
            await _productRepository.SaveChangesAsync();

            return new(_mapper.Map<ProductDto>(product));
        }

        public async Task<ResponseModel<List<ProductDto>>> GetAll()
        {
            var products = await _productRepository.GetAllAsync();

            if (!products.Any())
                return new($"Product topilmadi", HttpStatusCode.NotFound);

            return new(_mapper.Map<List<ProductDto>>(products));
        }

        public async Task<ResponseModel<PagedResult<ProductDto>>> GetPagedProducts(PagedQuery q)
        {    
           // var key = CacheKeys.ProductsPaged(q.PageNumber, q.PageSize, q.SortBy, q.IsDescending, q.Filters);

            var query = _productRepository.GetAsQueryable().AsNoTracking();

            if (q.Filters != null && q.Filters.Any())
            {
                query = query.ApplyFilters(q.Filters);
            }

            if(!string.IsNullOrWhiteSpace(q.SortBy))
            {
                query = query.ApplySorting(q.SortBy, q.IsDescending);
            }
            else
            {
                query = query.OrderByDescending(p => p.Id);
            }

            var item = await query.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                CreatedAt = p.CreatedAt,
                Image = p.Image,
                Quantity = p.Quantity,
                CompanyBranchId = p.CompanyBranchId,
                CategoryId = p.CategoryId,
                BranchName = p.CompanyBranch.Name,
                AverageRating = p.Comments.Any() ? p.Comments.Average(c => c.StarRating) : 0,
                CommentsCount = p.Comments.Count
            }).ToPagedListAsync(q.PageNumber, q.PageSize);

            return new("Muvaffaqiyatli", HttpStatusCode.OK, item);
        }

        public async Task<ResponseModel<ProductDto>> GetById (int id)
        {
            var key = CacheKeys.Product(id);

            var cached = await _cache.GetAsync<ProductDto>(key);
            if(cached != null)
                return new(cached);

            var product = await _productRepository.GetAsQueryable()
                .Include(p => p.CompanyBranch)
                .Include(p => p.Comments)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return new($"Product {id} topilmadi", HttpStatusCode.NotFound);

            var dto = _mapper.Map<ProductDto>(product);
            dto.BranchName = product.CompanyBranch?.Name;
            dto.AverageRating = product.Comments?.Any() == true
                ? product.Comments.Average(c => c.StarRating)
                : 0;
            dto.CommentsCount = product.Comments?.Count ?? 0;

            await _cache.SetAsync(key, dto, TimeSpan.FromMinutes(_cacheSettings.ProductMinutes));

            return new(dto);
        }

        public async Task<ResponseModel<ProductDto>> UpdateProduct (UpdateProductDto dto)
        {
            var product = await _productRepository.GetByIdAsync(dto.Id);

            if (product == null)
                return new($"Product {dto.Id} topilmadi", HttpStatusCode.NotFound);

            _mapper.Map(dto, product);
            await _productRepository.SaveChangesAsync();
            await _cache.RemoveAsync(CacheKeys.Product(dto.Id));
            await _cache.RemoveAsync(CacheKeys.ProductsAll);

            return new(_mapper.Map<ProductDto>(product));
        } 

        public async Task<bool> Deleteproduct (int id)
        {
           return await _productRepository.DeleteAsync(id);
        }

        public async Task<ResponseModel<string>> UploadProductImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return new("Fayl topilmadi", HttpStatusCode.BadRequest);

            if (file.Length > 5 * 1024 * 1024)
                return new("Fayl hajmi 5MB dan oshmasligi kerak", HttpStatusCode.BadRequest);

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                return new("Faqat .jpg, .jpeg, .png, .webp rasmlar qabul qilinadi", HttpStatusCode.BadRequest);

            var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Products");
            Directory.CreateDirectory(folder);

            var uniqueFileName = $"{Guid.NewGuid()}{extension}";

            using (var stream = new FileStream(Path.Combine(folder, uniqueFileName), FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return new("Rasm muvaffaqiyatli yuklandi", HttpStatusCode.OK, $"/Products/{uniqueFileName}");
        }
    }
}
