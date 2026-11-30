using Application.DTOs.Auth;
using Application.Extentions;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.ResponseCaching;
using System.Net;
using Telegram.Bot.Types.Payments;

namespace OnlineShop.Controllers
{
    public class AuthController : BaseController
    {
        private readonly IAuthService _authService;
        public record RefreshRequest(string RefreshToken);
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("Register")]
        public async Task<ResponseModel<string>> Register(RegisterDto dto)
            => await _authService.RegisterAsync(dto);
        
        [HttpPost("ConfirmEmail")]
        public async Task<ResponseModel<AuthResponseDto>> ConfirmEmail(ConfirmEmailDto dto)
            => await _authService.ConfirmEmailAsync(dto);

        [HttpPost("Login")]
        public async Task<ResponseModel<AuthResponseDto>> Login(LoginDto dto)
            => await _authService.LoginAsync(dto);

        [HttpPost("ForgotPassword")]
        public async Task<ResponseModel<string>> ForgotPassword(ForgotPasswordDto dto)
            => await _authService.ForgotPasswordAsync(dto);
        
        [HttpPost("ResetPassword")]
        public async Task<ResponseModel<string>> ResetPassword(ResetPasswordDto dto)
            => await _authService.ResetPasswordAsync(dto);

        [HttpPost("TelegramAuth")]
        public async Task<ResponseModel<AuthResponseDto>> TelegramAuth(TelegramAuthDto dto)
            => await _authService.TelegramAuthAsync(dto);

        [HttpPost("telegram-login")]
        [AllowAnonymous]
        public async Task<ResponseModel<AuthResponseDto>> TelegramLogin([FromBody] TelegramLoginCodeDto dto)
            => await _authService.TelegramLoginByCodeAsync(dto.Code);
       
        [HttpPost("telegram-miniapp")]
        [AllowAnonymous]
        public async Task<ResponseModel<AuthResponseDto>> TelegramMiniApp([FromBody] TelegramMiniAppDto dto)
            => await _authService.TelegramMiniAppLoginAsync(dto.InitData);

        [HttpPost("refresh")]
        public async Task<ResponseModel<AuthResponseDto>> Refresh(RefreshRequest req)
           => await _authService.RefreshTokenAsync(req.RefreshToken);

        [HttpPost("logout")]
        public async Task<ResponseModel<string>> Logout(RefreshRequest req)
            => await _authService.LogoutAsync(req.RefreshToken);
    }
}
