using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PortfolioMvc.Common;
using PortfolioMvc.Modules.SocialPublishing.Data;
using PortfolioMvc.Modules.Users.Models;
using PortfolioMvc.Infrastructure.Persistence.BaseRepository;

namespace PortfolioMvc.Infrastructure.Persistence.Repositories;

public sealed class AdminUserRepository
{
    private readonly SocialPublishingDb _db;
    private readonly IBaseRepository<AdminUser> _users;

    public AdminUserRepository(SocialPublishingDb db, IBaseRepository<AdminUser> users)
    {
        _db = db;
        _users = users;
    }

    public Task<PaginatedResult<UserRow>> GetPageAsync(int page, CancellationToken ct) =>
        _users.Query().OrderBy(x => x.Username).ThenBy(x => x.Id)
            .Select(x => new UserRow(x.Id, x.Username, x.Role, x.IsActive)).ToPageAsync(page, 25, ct);

    public Task<AdminUser?> FindByUsernameAsync(string username, CancellationToken ct)
    {
        var normalized = username.Trim().ToUpperInvariant();
        return _users.Query().FirstOrDefaultAsync(x => x.NormalizedUsername == normalized, ct);
    }

    public async Task<RepositoryResult> AddAsync(AdminUser user, CancellationToken ct)
    {
        _db.AdminUsers.Add(user);
        try
        {
            await _db.SaveChangesAsync(ct);
            return new(RepositoryOutcome.Success);
        }
        catch (DbUpdateException error) when (error.InnerException is SqlException { Number: 2601 or 2627 })
        {
            _db.Entry(user).State = EntityState.Detached;
            return new(RepositoryOutcome.Conflict, "Tên đăng nhập đã tồn tại.");
        }
    }

    public async Task<RepositoryResult> UpdateAsync(int id, string role, bool active, CancellationToken ct)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        var user = await _db.AdminUsers.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (user is null) return new(RepositoryOutcome.Missing);
        if (user.Role == AdminUser.SuperAdmin) return new(RepositoryOutcome.Forbidden);
        if (user.IsActive && user.Role == AdminUser.Administrator && (!active || role != AdminUser.Administrator)
            && !await _db.AdminUsers.AnyAsync(x => x.Id != id && x.IsActive
                && (x.Role == AdminUser.SuperAdmin || x.Role == AdminUser.Administrator), ct))
            return new(RepositoryOutcome.Conflict, "Cần giữ ít nhất một quản trị viên đang hoạt động.");

        user.Role = role;
        user.IsActive = active;
        await _db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return new(RepositoryOutcome.Success);
    }
}
