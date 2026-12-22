using Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Application.Services.Alert
{
    public class TelegramAlertService : ITelegramAlertService
    {
        private static readonly ConcurrentDictionary<string, DateTime> _lastSent = new();
        private static readonly TimeSpan _cooldown = TimeSpan.FromMinutes(10);

        private readonly HttpClient _http;
        private readonly ILogger<TelegramAlertService> _logger;
        private readonly string? _token;
        private readonly string? _chatId;

        public TelegramAlertService(HttpClient http, IConfiguration config, ILogger<TelegramAlertService> logger)
        {
            _http = http;
            _logger = logger;
            _token = config["Telegram:AlertBotToken"];
            _chatId = config["Telegram:AlertChatId"];
        }
        public async Task SendErrorAsync(Exception ex, string method, string path, string? userId)
        {
            if (string.IsNullOrWhiteSpace(_token) || string.IsNullOrWhiteSpace(_chatId))
                return;

            // Bir xil xatoni (tur + endpoint + xabar) 10 daqiqada bir marta yuborish
            var key = Hash($"{ex.GetType().Name}|{method}|{path}|{ex.Message}");
            var now = DateTime.UtcNow;

            if (_lastSent.TryGetValue(key, out var last) && now - last < _cooldown)
                return;

            _lastSent[key] = now;
            CleanupOld(now);

            var text = new StringBuilder();
            text.AppendLine("🔴 <b>OnlineShop xatosi</b>");
            text.AppendLine($"🕒 {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            text.AppendLine($"📍 <code>{Encode(method)} {Encode(path)}</code>");
            if (!string.IsNullOrEmpty(userId))
                text.AppendLine($"👤 User ID: {Encode(userId)}");
            text.AppendLine($"❗ <b>{Encode(ex.GetType().Name)}</b>");
            text.AppendLine(Encode(Mask(Truncate(ex.Message, 300))));
            text.AppendLine();
            text.AppendLine($"<pre>{Encode(Mask(Truncate(FirstFrames(ex), 700)))}</pre>");

            try
            {
                var url = $"https://api.telegram.org/bot{_token}/sendMessage";
                var content = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["chat_id"] = _chatId!,
                    ["parse_mode"] = "HTML",
                    ["text"] = Truncate(text.ToString(), 3900)
                });
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                await _http.PostAsync(url, content, cts.Token);
            }
            catch (Exception sendEx)
            {
                // Telegram ishlamasa ilova ishlashda davom etadi
                _logger.LogWarning("Telegram alert yuborilmadi: {Message}", sendEx.Message);
            }
        }

        private static string FirstFrames(Exception ex)
            => string.Join("\n", (ex.StackTrace ?? "").Split('\n').Take(5).Select(l => l.Trim()));

        private static string Truncate(string s, int max)
            => s.Length <= max ? s : s[..max] + "...";

        private static string Encode(string s) => WebUtility.HtmlEncode(s);

        // Parol, token, connection string kabi narsalarni yashirish
        private static string Mask(string s)
            => Regex.Replace(s, @"(?i)(password|pwd|token|secret|apikey|api_key)\s*[=:]\s*[^;,\s]+", "$1=***");

        private static string Hash(string s)
            => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)))[..16];

        private static void CleanupOld(DateTime now)
        {
            if (_lastSent.Count < 500) return;
            foreach (var kv in _lastSent.Where(k => now - k.Value > _cooldown).ToList())
                _lastSent.TryRemove(kv.Key, out _);
        }
    }
}
