using Application.DTOs.CurierDto;
using Application.Extentions;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface ICurierService
    {
        Task<ResponseModel<int>> CreateCurier(int userId, CreateCurierDto dto);
        Task<ResponseModel<CurierResponseDto>> GetById(int id);
        Task<ResponseModel<PagedResult<CurierResponseDto>>> GetAll(PagedQuery filter);
        Task<ResponseModel<bool>> Update(int id, UpdateCurierDto dto);
        Task<ResponseModel<bool>> UpdateLocation(int curierId, UpdateCurierLocationDto dto);
        Task<ResponseModel<bool>> SetOnline(int curierId, bool isOnline);
        Task<ResponseModel<CurierResponseDto>> GetCurierProfileByUserIdAsync(int userId);
        Task<ResponseModel<CurierResponseDto>> UpdateCurierProfileAsync(CurierProfile curierProfile);
        Task<ResponseModel<bool>> ApproveCurier(int curierProfileId, int adminId);
        Task<ResponseModel<bool>> RejectCurier(int curierProfileId, int adminId);
        Task<ResponseModel<string>> UploadPhotoAsync(IFormFile file);

    }
}
