using Application.DTOs.CurierDto;
using Application.Extentions;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace OnlineShop.Controllers
{
    [Authorize]
    public class CurierController : BaseController
    {
        private readonly ICurierService _curierService;
        public CurierController(ICurierService curierService) => _curierService = curierService;
        
        [HttpPost("apply")]
        public async Task<ResponseModel<int>> ApplyForCurierAsync(CreateCurierDto dto)
        {
            return await _curierService.CreateCurier(User.GetUserId(), dto);
        }

        [HttpGet("profile")]
        public async Task<ResponseModel<CurierResponseDto>> GetCurierProfileAsync()
        {
            return await _curierService.GetCurierProfileByUserIdAsync(User.GetUserId());
        }

        [HttpPut("online")]
        public async Task<ResponseModel<bool>> SetOnlineAsync([FromQuery] bool isOnline)
        {
            return await _curierService.SetOnline(User.GetUserId(), isOnline);
        }

        [HttpPut("location")]
        public async Task<ResponseModel<bool>> UpdateLocationAsync(UpdateCurierLocationDto dto)
        {
            return await _curierService.UpdateLocation(User.GetUserId(), dto);
        }

        [HttpGet] 
        public async Task<ResponseModel<PagedResult<CurierResponseDto>>> GetAll([FromQuery] PagedQuery filter)
        {
            return await _curierService.GetAll(filter);
        }

        [HttpGet("get-by-id")]
        public async Task<ResponseModel<CurierResponseDto>> GetById(int id)
        {
            return await _curierService.GetById(id);
        }

        [Authorize(Roles = "SuperAdmin,CompanyAdmin,BranchManager")]
        [HttpPut("{id}/approve")]
        public async Task<ResponseModel<bool>> Approve(int id)
        {
            var adminId = User.GetUserId();
            return await _curierService.ApproveCurier(id, adminId);
        }

        [Authorize(Roles = "SuperAdmin,CompanyAdmin,BranchManager")]
        [HttpPut("{id}/reject")]
        public async Task<ResponseModel<bool>> Reject(int id)
        {
            var adminId = User.GetUserId();
            return await _curierService.RejectCurier(id, adminId);
        }

        [HttpPut("{id}")]
        public async Task<ResponseModel<bool>> UpdateCurier(int id, UpdateCurierDto dto)
        {
            return await _curierService.Update(id, dto);
        }

        [HttpPost("UploadPhoto")]
        public async Task<ResponseModel<string>> UploadPhotoAsync(IFormFile file)
        {
            return await _curierService.UploadPhotoAsync(file);
        }
    }
}
