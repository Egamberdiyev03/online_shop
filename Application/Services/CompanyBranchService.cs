using Application.DTOs.CompanyBranch;
using Application.DTOs.Product;
using Application.Extentions;
using Application.Interfaces;
using Application.Interfaces.RedisCache;
using Application.RedisCacheSettings;
using AutoMapper;
using DataAccess.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class CompanyBranchService : ICompanyBranchService
    {
        private readonly IRepository<CompanyBranch> _branchRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly ICacheService _cache;
        private readonly CacheSettings _cacheSettings;
        private readonly IMapper _mapper;

        public CompanyBranchService(
            IRepository<CompanyBranch> branchRepository,
            IRepository<Product> productRepository,
            ICacheService cache,
            IOptions<CacheSettings> cacheOptions,
            IMapper mapper
            )
        {
            _branchRepository = branchRepository;
            _productRepository = productRepository;
            _cache = cache;
            _cacheSettings = cacheOptions.Value;
            _mapper = mapper;
        }
        public async Task<CompanyBranchDto> CreateCompanyBranch(CreateCompanyBranchDto dto)
        {
            var combranch = new CompanyBranch
            {
                Address = dto.Address,
                CompanyId = dto.CompanyId,
                PhoneNumber = dto.PhoneNumber,
                Name = dto.Name,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude
            };
            await _branchRepository.AddAsync(combranch);
            await _branchRepository.SaveChangesAsync();
            await _cache.RemoveAsync(CacheKeys.CompanyBranchesAll);

            return new CompanyBranchDto
            {
                Id = combranch.Id,
                Address = combranch.Address,
                Name = combranch.Name,
                CompanyId = combranch.CompanyId,
                PhoneNumber = combranch.PhoneNumber,
                Latitude = combranch.Latitude,
                Longitude = combranch.Longitude
            };
        }

        public async Task<List<CompanyBranchDto>> GetAllCompanyBranchesAsync()
        {
            var key = CacheKeys.CompanyBranchesAll;

            var cached = await _cache.GetAsync<List<CompanyBranchDto>>(key);
            if (cached !=null)
                        return cached;

            var combranches = await _branchRepository.GetAsQueryable().
                Select(c => new CompanyBranchDto
                {
                    Id = c.Id,
                    Address = c.Address,
                    Name = c.Name,
                    Latitude = c.Latitude,
                    Longitude = c.Longitude,
                    CompanyId = c.CompanyId,
                    PhoneNumber = c.PhoneNumber
                }).ToListAsync();

            await _cache.SetAsync(key, combranches, TimeSpan.FromMinutes(_cacheSettings.CompanyBranchListMinutes));

            return combranches;
        }

        public async Task<ResponseModel<CompanyBranchDto>> GetByIdCompanyBranch (int id)
        {
            var key = CacheKeys.CompanyBranch(id);
            var cached = await _cache.GetAsync<CompanyBranchDto>(key);
            if (cached != null)
                return new(cached);

            var combranch = await _branchRepository.GetByIdAsync(id);
            if (combranch == null)
                return new($"CompanyBranch {id} topilmadi",System.Net.HttpStatusCode.NotFound);

            var dto = new CompanyBranchDto
            {
                Id = combranch.Id,
                Address = combranch.Address,
                Name = combranch.Name,
                PhoneNumber = combranch.PhoneNumber,
                CompanyId = combranch.CompanyId,
                Latitude = combranch.Latitude,
                Longitude = combranch.Longitude
            };

            await _cache.SetAsync(key, dto, TimeSpan.FromMinutes(_cacheSettings.CompanyBranchMinutes));

            return new(dto);
        }
        
        public async Task<ResponseModel<CompanyBranchDto>> UpdateCompanyBranch (UpdateCompanyBranchDto dto)
        {
            var combranch = await _branchRepository.GetByIdAsync(dto.Id);

            if (combranch == null)
                return new($"CompanyBranch {dto.Id} topilmadi",System.Net.HttpStatusCode.NotFound);

            _mapper.Map(dto, combranch);

            await _branchRepository.SaveChangesAsync();

            await _cache.RemoveAsync(CacheKeys.CompanyBranch(dto.Id));
            await _cache.RemoveAsync(CacheKeys.CompanyBranchesAll);

            return new(_mapper.Map<CompanyBranchDto>(combranch));
        }

        public async Task<ResponseModel<bool>> DeleteCompanyBranch (int id)
        {
            await _cache.RemoveAsync(CacheKeys.CompanyBranch(id));
            await _cache.RemoveAsync(CacheKeys.CompanyBranchesAll);
            return new(await _branchRepository.DeleteAsync(id));  
        }

        public async Task<List<ProductDto>> GetCompanyBranchAllProduct(int companybranchid)
        {
          var products =  await  _productRepository.GetAsQueryable()
                .Where(c => c.CompanyBranchId == companybranchid)
                .ToListAsync();

            return _mapper.Map<List<ProductDto>>(products);
        }
    }
}
