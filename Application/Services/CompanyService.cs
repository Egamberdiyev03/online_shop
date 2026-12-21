using Application.DTOs.Company;
using Application.DTOs.CompanyBranch;
using Application.Extentions;
using Application.Interfaces;
using Application.Interfaces.RedisCache;
using Application.RedisCacheSettings;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using DataAccess.Repositories;
using Domain.Entities;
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
    public  class CompanyService : ICompanyService
    {
        private readonly IRepository<Company> _companyRepository;
        private readonly IRepository<CompanyBranch> _companyBranchRepository;
        private readonly ICacheService _cache;
        private readonly CacheSettings _cacheSettings;  
        private readonly IMapper _mapper;

        public CompanyService(
            IRepository<Company> companyrepository,
            IRepository<CompanyBranch> companyBranchRepository,
            ICacheService cache,
            IOptions<CacheSettings> cacheOptions,
            IMapper mapper)
        {
            _companyRepository = companyrepository;
            _companyBranchRepository = companyBranchRepository;
            _cache = cache;
            _cacheSettings = cacheOptions.Value;
            _mapper = mapper;
        }

        public async Task<CompanyDto> CreateCompany (CreateCompanyDto dto)
        {
           var company = _mapper.Map<Company>(dto);
            await  _companyRepository.AddAsync(company);
            await _companyRepository.SaveChangesAsync();
            await _cache.RemoveAsync(CacheKeys.CompaniesAll);

            return _mapper.Map<CompanyDto>(company);
        }

        public async Task<ResponseModel<CompanyDto>> GetCompanyById(int id)
        {
            var key = CacheKeys.Company(id);
            var cached = await _cache.GetAsync<CompanyDto>(key);
            if (cached != null)
                return new(cached);

            var company = await _companyRepository.GetByIdAsync(id);

            if (company == null)
                return new($"Company topilmadi (ID: {id})", HttpStatusCode.NotFound);

            var companyDto = _mapper.Map<CompanyDto>(company);

            await _cache.SetAsync(key, companyDto, TimeSpan.FromMinutes(_cacheSettings.CompanyBranchMinutes));

            return new(companyDto);
        }

        public async Task<List<CompanyDto>> GetAllCompanies()
        {
            var key = CacheKeys.CompaniesAll;
            var cached = await _cache.GetAsync<List<CompanyDto>>(key);
            if (cached != null)
                return cached;

            var companies = await _companyRepository.GetAllAsync();

            var companyDtos = _mapper.Map<List<CompanyDto>>(companies);

            await _cache.SetAsync(key, companyDtos, TimeSpan.FromMinutes(_cacheSettings.CompanyBranchMinutes));

            return companyDtos;
        }

        public async Task<ResponseModel<CompanyDto>> UpdateCompany( UpdateCompanyDto dto)
        {
            var company = await _companyRepository.GetByIdAsync(dto.Id);

            if (company == null)
                return new($"Company topilmadi (ID: {dto.Id})", HttpStatusCode.NotFound);

            _mapper.Map(dto, company);   

            await _companyRepository.SaveChangesAsync();

            await _cache.RemoveAsync(CacheKeys.Company(dto.Id));
            await _cache.RemoveAsync(CacheKeys.CompaniesAll);

            return new(_mapper.Map<CompanyDto>(company));
        }

        public async Task<ResponseModel<bool>> DeleteCompany(int id)
        {
            var company = await _companyRepository.GetByIdAsync(id);

            if (company == null)
                return new($"Company topilmadi (ID: {id})", HttpStatusCode.NotFound);

            await _companyRepository.DeleteAsync(id);
            await _companyRepository.SaveChangesAsync();

            await _cache.RemoveAsync(CacheKeys.Company(id));
            await _cache.RemoveAsync(CacheKeys.CompaniesAll);

            return new(true);
        }

        public async Task<ResponseModel<List<CompanyBranchDto>>> GetBranchesByCompanyId(int companyId)
        {
            var key = CacheKeys.CompanyBranchesByCompany(companyId);
            var cached = await _cache.GetAsync<List<CompanyBranchDto>>(key);
            if (cached != null)
                return new(cached);

            var company = await _companyRepository.GetByIdAsync(companyId);

            if (company == null)
                return new("Bu company mavjud emas", HttpStatusCode.BadRequest);

            var companyBranches = await _companyBranchRepository.GetAsQueryable()
                .Where(d=>d.CompanyId==companyId)
                .ToListAsync();

            if (!companyBranches.Any())
                return new($"bu company branchlari mavjud emas", HttpStatusCode.NotFound);

            var companyBranchDtos = _mapper.Map<List<CompanyBranchDto>>(companyBranches);

            await _cache.SetAsync(key, companyBranchDtos, TimeSpan.FromMinutes(_cacheSettings.CompanyBranchMinutes));

            return new(companyBranchDtos);
        }
    }
}
