using Application.DTOs.Category;
using Application.Extentions;
using Application.Interfaces;
using Application.Interfaces.RedisCache;
using Application.RedisCacheSettings;
using DataAccess.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IRepository<Category> _repository;
        private readonly ICacheService _cache;
        private readonly CacheSettings _cacheSettings;
        public CategoryService(IRepository<Category> repository, ICacheService cache, IOptions<CacheSettings> cacheOptions)
        {
            _repository = repository;
            _cache = cache;
            _cacheSettings = cacheOptions.Value;
        }

        public async Task<CategoryDto> CreateCategory (CreateCategoryDto category)
        {
            var categoryEntity = new Category
            {
                Title = category.Title,
                Description = category.Description,
                IsActive = category.isActive
            };
            await _repository.AddAsync(categoryEntity);
            await _repository.SaveChangesAsync();
            await _cache.RemoveAsync(CacheKeys.CategoriesAll);

            return new CategoryDto
            {
                Id = categoryEntity.Id,
                Title = categoryEntity.Title,
                Description = categoryEntity.Description,
                isActive = category.isActive
            };
        }
        public async Task<List<CategoryDto>> GetAll()
        {
            var cached = await _cache.GetAsync<List<CategoryDto>>(CacheKeys.CategoriesAll);
            if (cached is not null)
                return cached;


            var categories = await _repository.GetAsQueryable()
                .OrderBy(c => c.Id)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    isActive = c.IsActive
                }).ToListAsync();

            if (categories == null || categories.Count == 0)
                return new List<CategoryDto>();

            await _cache.SetAsync(
                CacheKeys.CategoriesAll,
                categories,
                TimeSpan.FromMinutes(_cacheSettings.CategoryListMinutes));

            return categories;
        }
        public async Task<ResponseModel<CategoryDto>> GetById(int id)
        {
            var cacheKey = CacheKeys.Category(id);

            var cachedCategory = await _cache.GetAsync<CategoryDto>(cacheKey);
            if (cachedCategory != null)
                return new(cachedCategory);

            var category=await _repository.GetByIdAsync(id);

            if (category == null)
                return   new($"Category {id} topilmadi",HttpStatusCode.NotFound);

            var dto = new CategoryDto
            {
                Id = category.Id,
                Title = category.Title,
                Description = category.Description,
                isActive = category.IsActive
            };

            await _cache.SetAsync(cacheKey, dto, TimeSpan.FromMinutes(_cacheSettings.CategoryMinutes));

            return new(dto);
        }


        public async Task<ResponseModel<CategoryDto>> UpdateCategory(UpdateCategoryDto category)
        {
            var updatecategory= await _repository.GetByIdAsync(category.Id);

            if (updatecategory == null)
                return new($"category {category.Title} topilmadi",HttpStatusCode.NotFound);

            updatecategory.Title = category.Title;
            updatecategory.Description = category.Description;
            updatecategory.IsActive = category.isActive;

            await _repository.SaveChangesAsync();

            await _cache.RemoveAsync(CacheKeys.Category(category.Id));
            await _cache.RemoveAsync(CacheKeys.CategoriesAll);

            return new(new CategoryDto
            {
                Id = updatecategory.Id,
                Title = updatecategory.Title,
                Description = updatecategory.Description,
                isActive = updatecategory.IsActive
            });
        }

        public async Task<bool> DeleteCategory (int categoryId)
        {
            await _cache.RemoveAsync(CacheKeys.Category(categoryId));
            await _cache.RemoveAsync(CacheKeys.CategoriesAll);
            return await   _repository.DeleteAsync(categoryId);
        }
    }
}
