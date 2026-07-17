using ExamSystem.Application.Ports.Out;
using ExamSystem.Domain.Entities;
using ExamSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Infrastructure.Persistence.Repositories;

public class OtpRepository : IOtpRepository
{
    private readonly AppDbContext _context;

    public OtpRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<OtpCode> CreateAsync(OtpCode otp)
    {
        _context.OtpCodes.Add(otp);
        await _context.SaveChangesAsync();
        return otp;
    }

    public async Task<OtpCode?> GetValidOtpAsync(int userId, string code)
    {
        return await _context.OtpCodes
            .FirstOrDefaultAsync(o =>
                o.UserId == userId &&
                o.Code == code &&
                o.IsUsed == false &&
                o.ExpiresAt > DateTime.UtcNow);
    }

    public async Task MarkAsUsedAsync(int otpId)
    {
        var otp = await _context.OtpCodes.FindAsync(otpId);
        if (otp != null)
        {
            otp.IsUsed = true;
            await _context.SaveChangesAsync();
        }
    }
}