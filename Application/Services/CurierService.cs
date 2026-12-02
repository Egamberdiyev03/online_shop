using Application.DTOs.CurierDto;
using Application.Extentions;
using Application.Interfaces;
using AutoMapper;
using AutoMapper.Configuration.Annotations;
using DataAccess.Filter;
using DataAccess.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class CurierService : ICurierService
    {
        private readonly IRepository<CurierProfile> _curierRepository;
        private readonly IRepository<User> _userRepository;
        private readonly INotificationService _notificationservice;

        public CurierService(IRepository<CurierProfile> curierRepository, IRepository<User> userRepository, INotificationService notificationservice)
        {
            _curierRepository = curierRepository;
            _userRepository = userRepository;
            _notificationservice = notificationservice;
        }
        public async Task<ResponseModel<int>> CreateCurier(int userId, CreateCurierDto dto)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return new("Foydalanuvchi topilmadi", HttpStatusCode.NotFound);

            if (user.Role != Role.Customer)
                return new("Faqat mijoz kuryerlikka ariza bera oladi", HttpStatusCode.BadRequest);

            var existing = await _curierRepository.GetAsQueryable()
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (existing != null && existing.Status != CurierStatus.Rejected)
                return new("Siz allaqachon ariza yuborgansiz yoki kuryer sifatida ro'yxatdan o'tgansiz", HttpStatusCode.BadRequest);

            CurierProfile profile;
            if (existing != null)
            {
                existing.VehicleType = dto.VehicleType;
                existing.License = dto.License;
                existing.ProfilePictureUrl = dto.ProfilePictureUrl;
                existing.CompanyId = dto.CompanyId;
                existing.CompanyBranchId = dto.CompanyBranchId;
                existing.IsActive = false;
                existing.IsOnline = false;
                existing.Status = CurierStatus.Pending;
                existing.CreatedAt = DateTime.UtcNow;
                profile = existing;
            }
            else
            {
                profile = new CurierProfile
                {
                    UserId = userId,
                    VehicleType = dto.VehicleType,
                    License = dto.License,
                    ProfilePictureUrl = dto.ProfilePictureUrl,
                    CompanyId = dto.CompanyId,
                    CompanyBranchId = dto.CompanyBranchId,
                    IsActive = false,      // admin tasdiqlamaguncha faol emas
                    IsOnline = false,
                    Status = CurierStatus.Pending,
                    CreatedAt = DateTime.UtcNow
                };

                await _curierRepository.AddAsync(profile);
            }

            await _curierRepository.SaveChangesAsync();

            try
            {
                var admins = await _userRepository.GetAsQueryable()
                    .Where(u => u.Role == Role.SuperAdmin ||
                                (u.Role == Role.BranchManager && u.CompanyBranchId == dto.CompanyBranchId))
                    .Select(u => u.Id)
                    .ToListAsync();

                await _notificationservice.SendToUsersAsync(admins,
                    NotificationFactory.CurierApplication(profile.Id, user.Name));
            }
            catch (Exception ex)
            {
                // Bildirishnoma yuborishda xatolik yuz berdi, lekin profil yaratildi
                // Log yoki xato ni qayta ishlash
            }
            return new("Ariza qabul qilindi", HttpStatusCode.OK, profile.Id);
        }

        private ResponseModel<bool>? ValidateAdminScope(User? admin, CurierProfile profile)
        {
            if (admin == null)
                return new("Admin topilmadi", HttpStatusCode.Unauthorized);

            if (admin.Role != Role.SuperAdmin &&
               (admin.CompanyId != profile.CompanyId ||
               (admin.Role == Role.BranchManager &&
                admin.CompanyBranchId != profile.CompanyBranchId)))
                return new("Ruxsat yo'q", HttpStatusCode.Forbidden);

            return null;
        }

        public async Task<ResponseModel<bool>> ApproveCurier(int curierProfileId, int adminId)
        {
            var profile = await _curierRepository
                .GetAsQueryable()
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == curierProfileId);

            if (profile == null)
                return new("Profil topilmadi", HttpStatusCode.NotFound);

            if (profile.IsActive)
                return new("Profil allaqachon tasdiqlangan", HttpStatusCode.BadRequest);

            if (profile.Status == CurierStatus.Rejected)
                return new("Rad etilgan arizani tasdiqlab bo'lmaydi. Mijoz qayta ariza yuborishi kerak.", HttpStatusCode.BadRequest);

            if (profile.User.Role != Role.Customer)
                return new("Bu foydalanuvchi kuryer bo'la olmaydi", HttpStatusCode.BadRequest);

            var admin = await _userRepository.GetByIdAsync(adminId);
            var scopeError = ValidateAdminScope(admin, profile);
            if (scopeError != null)
                return scopeError;

            var user = profile.User;

            profile.IsActive = true;
            profile.Status = CurierStatus.Approved;
            user.Role = Role.Curier;   // rolni faqat tasdiqlangandan keyin bering
            user.CompanyId = profile.CompanyId;
            user.CompanyBranchId = profile.CompanyBranchId;

            await _curierRepository.SaveChangesAsync();

            try
            {
                await _notificationservice.SendAsync(profile.UserId,
                    NotificationFactory.CurierApproved(profile.Id));
            }
            catch (Exception ex)
            {
                // Bildirishnoma yuborishda xatolik yuz berdi, lekin profil tasdiqlandi
                //_logger.LogWarning(ex, "Kuryer tasdiqlandi bildirishnomasi yuborilmadi: {ProfileId}", profile.Id);
            }
            return new(true);
        }

        public async Task<ResponseModel<PagedResult<CurierResponseDto>>> GetAll(PagedQuery filter)
        {
            var query = _curierRepository.GetAsQueryable().AsNoTracking();

            if(filter.Filters!=null && filter.Filters.Any())
            {
                query = query.ApplyFilters(filter.Filters);
            }

            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                query = query.ApplySorting(filter.SortBy, filter.IsDescending);
            }
            else
            {
                query = query.OrderByDescending(c => c.Id);
            }

            var item = await query.Select(c => new CurierResponseDto
            {
                Id = c.Id,
                UserId = c.UserId,
                Name = c.User.Name,
                Email = c.User.Email,
                PhoneNumber = c.User.PhoneNumber,
                VehicleType = c.VehicleType,
                License = c.License,
                ProfilePictureUrl = c.ProfilePictureUrl,
                Latitude = c.Latitude,
                Longitude = c.Longitude,
                IsActive = c.IsActive,
                IsOnline = c.IsOnline,
                Status = c.Status,
                CompanyId = c.CompanyId,
                CompanyBranchId = c.CompanyBranchId,
                CreatedAt = c.CreatedAt
            }).ToPagedListAsync(filter.PageNumber,filter.PageSize);

            return new("Muvaffaqiyatli", HttpStatusCode.OK, item);
        }

        public async Task<ResponseModel<CurierResponseDto>> GetById(int id)
        {
            var dto = await _curierRepository.GetAsQueryable()
           .AsNoTracking()
           .Where(c => c.Id == id)
           .Select(c => new CurierResponseDto
              {
                Id = c.Id,
                UserId = c.UserId,
                Name = c.User.Name,
                Email = c.User.Email,
                PhoneNumber = c.User.PhoneNumber,
                VehicleType = c.VehicleType,
                License = c.License,
                ProfilePictureUrl = c.ProfilePictureUrl,
                Latitude = c.Latitude,
                Longitude = c.Longitude,
                IsActive = c.IsActive,
                IsOnline = c.IsOnline,
                Status = c.Status,
                CompanyId = c.CompanyId,
                CompanyBranchId = c.CompanyBranchId,
                CreatedAt = c.CreatedAt
               }) .FirstOrDefaultAsync();

            if (dto == null)
                return new("Kuryer topilmadi", HttpStatusCode.NotFound);

            return new("Muvaffaqiyatli", HttpStatusCode.OK, dto);
        }

        public async Task<ResponseModel<CurierResponseDto>> GetCurierProfileByUserIdAsync(int userId)
        {
            var dto = await _curierRepository.GetAsQueryable()
             .AsNoTracking()
             .Where(c => c.UserId == userId)
             .Select(c => new CurierResponseDto
             {
              Id = c.Id,
              UserId = c.UserId,
              Name = c.User.Name,
              Email = c.User.Email,
              PhoneNumber = c.User.PhoneNumber,
              VehicleType = c.VehicleType,
              License = c.License,
              ProfilePictureUrl = c.ProfilePictureUrl,
              Latitude = c.Latitude,
              Longitude = c.Longitude,
              IsActive = c.IsActive,
              IsOnline = c.IsOnline,
              Status = c.Status,
              CompanyId = c.CompanyId,
              CompanyBranchId = c.CompanyBranchId,
              CreatedAt = c.CreatedAt
             }).FirstOrDefaultAsync();

            if (dto == null)
                return new("Kuryer profili topilmadi", HttpStatusCode.NotFound);

            return new("Muvaffaqiyatli", HttpStatusCode.OK, dto);
        }

        public async Task<ResponseModel<bool>> SetOnline(int userId, bool isOnline)
        {
           var curier = await _curierRepository.GetAsQueryable().FirstOrDefaultAsync(c => c.UserId == userId);

            if (curier == null)
                return new ResponseModel<bool>("Kuryer topilmadi", HttpStatusCode.NotFound);

            if (!curier.IsActive)
                return new("Akkaunt hali tasdiqlanmagan yoki faol emas", HttpStatusCode.Forbidden);

            curier.IsOnline = isOnline;
            await _curierRepository.SaveChangesAsync();

            return new ResponseModel<bool>(true);
        }

        public async Task<ResponseModel<bool>> Update(int id, UpdateCurierDto dto)
        {
            var curier = await _curierRepository.GetByIdAsync(id);
            
            if (curier == null)
                return new ResponseModel<bool>("Kuryer topilmadi", HttpStatusCode.NotFound);

            if (dto.VehicleType.HasValue) curier.VehicleType = dto.VehicleType.Value;
            if (dto.License != null) curier.License = dto.License;
            if (dto.ProfilePictureUrl != null) curier.ProfilePictureUrl = dto.ProfilePictureUrl;
            if (dto.IsActive.HasValue)
            {
                curier.IsActive = dto.IsActive.Value;
                curier.Status = dto.IsActive.Value ? CurierStatus.Approved : CurierStatus.Rejected;
            }

            await _curierRepository.UpdateAsync(curier);
            await _curierRepository.SaveChangesAsync();

            return new ResponseModel<bool>(true);
        }

        public Task<ResponseModel<CurierResponseDto>> UpdateCurierProfileAsync(CurierProfile curierProfile)
        {
           return Task.FromResult(new ResponseModel<CurierResponseDto>("Not implemented", HttpStatusCode.NotImplemented));
        }

        public async Task<ResponseModel<bool>> UpdateLocation(int userId, UpdateCurierLocationDto dto)
        {
            var curier = await _curierRepository.GetAsQueryable().FirstOrDefaultAsync(c => c.UserId == userId);

            if (curier == null)
                return new ResponseModel<bool>("Kuryer topilmadi", HttpStatusCode.NotFound);

            if (!curier.IsActive || !curier.IsOnline)
                return new("Joylashuv faqat online kuryer uchun yangilanadi", HttpStatusCode.BadRequest);

            curier.Latitude = dto.Latitude;
            curier.Longitude = dto.Longitude;

            await _curierRepository.SaveChangesAsync();
            return new(true);
        }

        public async Task<ResponseModel<bool>> RejectCurier(int curierProfileId, int adminId)
        {
            var profile = await _curierRepository.GetAsQueryable()
              .Include(c => c.User)
              .FirstOrDefaultAsync(c => c.Id == curierProfileId);

            if (profile == null)
                return new("Profil topilmadi", HttpStatusCode.NotFound);

            var admin = await _userRepository.GetByIdAsync(adminId);
            var scopeError = ValidateAdminScope(admin, profile);
            if (scopeError != null)
                return scopeError;

            if (!profile.IsActive && profile.Status == CurierStatus.Rejected)
                return new("Ariza allaqachon rad etilgan", HttpStatusCode.BadRequest);

            // Eski buyurtmalar bog'langan bo'lishi mumkin, o'chirmaymiz
            profile.IsActive = false;
            profile.IsOnline = false;
            profile.Status = CurierStatus.Rejected;
            if (profile.User.Role == Role.Curier)
                profile.User.Role = Role.Customer;

            await _curierRepository.SaveChangesAsync();

            try
            {
                await _notificationservice.SendAsync(profile.UserId,
                    NotificationFactory.CurierRejected(profile.Id));

            }
            catch (Exception ex)
            {
                // Bildirishnoma yuborishda xatolik yuz berdi, lekin profil rad etildi
                // Log yoki xato ni qayta ishlash 
            }

            return new(true);
        }

        public async Task<ResponseModel<string>> UploadPhotoAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return new("Fayl topilmadi", HttpStatusCode.BadRequest);

            if (file.Length > 3 * 1024 * 1024)
                return new("Rasm hajmi 3MB dan oshmasligi kerak", HttpStatusCode.BadRequest);

            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowed.Contains(extension))
                return new("Faqat .jpg, .jpeg, .png, .webp rasmlar qabul qilinadi", HttpStatusCode.BadRequest);

            if (!file.ContentType.StartsWith("image/"))
                return new("Fayl rasm bo'lishi kerak", HttpStatusCode.BadRequest);

            var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Curiers");
            Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid()}{extension}";

            using (var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return new("Rasm yuklandi", HttpStatusCode.OK, $"/Curiers/{fileName}");
        }
    }
}
