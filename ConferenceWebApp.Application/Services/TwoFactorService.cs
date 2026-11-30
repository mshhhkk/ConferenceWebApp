using ConferenceWebApp.Application.Interfaces.Repositories;
using ConferenceWebApp.Application.Interfaces.Services;
using ConferenceWebApp.Domain;
using ConferenceWebApp.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;

namespace ConferenceWebApp.Application.Services;

public class TwoFactorService(
    ITwoFactorCodeRepository twoFactorCodeRepository,
    UserManager<User> userManager,
    ILogger<TwoFactorService> logger) : ITwoFactorService
{
    private readonly ITwoFactorCodeRepository _twoFactorCodeRepository = twoFactorCodeRepository;
    private readonly UserManager<User> _userManager = userManager;
    private readonly ILogger<TwoFactorService> _logger = logger;

    public string GenerateCode()
    {
        using var rng = RandomNumberGenerator.Create();

        var bytes = new byte[4];
        rng.GetBytes(bytes);

        var number = BitConverter.ToUInt32(bytes, 0) % 1_000_000;
        var code = number.ToString("D6");

        _logger.TwoFactorCodeGenerated();

        return code;
    }

    public async Task StoreCodeAsync(string email, string code)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user == null)
        {
            _logger.TwoFactorUserNotFound(email);
            throw new Exception("Пользователь не найден");
        }

        var twoFactorCode = new TwoFactorCode
        {
            UserId = user.Id,
            Code = code,
            ExpirationTime = DateTime.UtcNow.AddMinutes(3)
        };

        await _twoFactorCodeRepository.AddAsync(twoFactorCode);

        _logger.TwoFactorCodeStored(email, twoFactorCode.ExpirationTime);
    }

    public async Task<bool> ValidateCodeAsync(string email, string inputCode)
    {
        var twoFactorCode = await _twoFactorCodeRepository.GetLatestByEmailAsync(email);

        if (twoFactorCode == null)
        {
            _logger.TwoFactorCodeNotFound(email);
            return false;
        }

        if (twoFactorCode.ExpirationTime < DateTime.UtcNow)
        {
            _logger.TwoFactorCodeExpired(email, twoFactorCode.ExpirationTime);
            return false;
        }

        if (twoFactorCode.Code != inputCode)
        {
            _logger.TwoFactorCodeInvalid(email);
            return false;
        }

        await _twoFactorCodeRepository.RemoveAsync(twoFactorCode);

        _logger.TwoFactorCodeValidated(email);

        return true;
    }
}