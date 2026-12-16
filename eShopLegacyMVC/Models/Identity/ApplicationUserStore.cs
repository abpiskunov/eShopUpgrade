using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace eShopLegacyMVC.Models.Identity
{
    // ASP.NET Core Identity user store on EF6 over the Identity 2 tables.
    public class ApplicationUserStore :
        IUserStore<ApplicationUser>,
        IUserPasswordStore<ApplicationUser>,
        IUserEmailStore<ApplicationUser>,
        IUserSecurityStampStore<ApplicationUser>,
        IUserLockoutStore<ApplicationUser>,
        IUserPhoneNumberStore<ApplicationUser>,
        IUserTwoFactorStore<ApplicationUser>,
        IUserRoleStore<ApplicationUser>,
        IUserClaimStore<ApplicationUser>
    {
        private readonly ApplicationDbContext _db;

        public ApplicationUserStore(ApplicationDbContext db)
        {
            _db = db;
        }

        public void Dispose() => _db.Dispose();

        // IUserStore
        public Task<string> GetUserIdAsync(ApplicationUser user, CancellationToken ct) => Task.FromResult(user.Id);
        public Task<string> GetUserNameAsync(ApplicationUser user, CancellationToken ct) => Task.FromResult(user.UserName);
        public Task SetUserNameAsync(ApplicationUser user, string userName, CancellationToken ct) { user.UserName = userName; return Task.CompletedTask; }

        // Identity 2 stores no normalized columns; lookups rely on the database's case-insensitive collation.
        public Task<string> GetNormalizedUserNameAsync(ApplicationUser user, CancellationToken ct) => Task.FromResult(user.UserName);
        public Task SetNormalizedUserNameAsync(ApplicationUser user, string normalizedName, CancellationToken ct) => Task.CompletedTask;

        public async Task<IdentityResult> CreateAsync(ApplicationUser user, CancellationToken ct)
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync(ct);
            return IdentityResult.Success;
        }

        public async Task<IdentityResult> UpdateAsync(ApplicationUser user, CancellationToken ct)
        {
            if (_db.Entry(user).State == EntityState.Detached)
            {
                _db.Users.Attach(user);
                _db.Entry(user).State = EntityState.Modified;
            }
            await _db.SaveChangesAsync(ct);
            return IdentityResult.Success;
        }

        public async Task<IdentityResult> DeleteAsync(ApplicationUser user, CancellationToken ct)
        {
            _db.Users.Remove(user);
            await _db.SaveChangesAsync(ct);
            return IdentityResult.Success;
        }

        public Task<ApplicationUser> FindByIdAsync(string userId, CancellationToken ct) =>
            _db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);

        public Task<ApplicationUser> FindByNameAsync(string normalizedUserName, CancellationToken ct) =>
            _db.Users.FirstOrDefaultAsync(u => u.UserName.ToUpper() == normalizedUserName.ToUpper(), ct);

        // IUserPasswordStore
        public Task SetPasswordHashAsync(ApplicationUser user, string passwordHash, CancellationToken ct) { user.PasswordHash = passwordHash; return Task.CompletedTask; }
        public Task<string> GetPasswordHashAsync(ApplicationUser user, CancellationToken ct) => Task.FromResult(user.PasswordHash);
        public Task<bool> HasPasswordAsync(ApplicationUser user, CancellationToken ct) => Task.FromResult(!string.IsNullOrEmpty(user.PasswordHash));

        // IUserEmailStore
        public Task SetEmailAsync(ApplicationUser user, string email, CancellationToken ct) { user.Email = email; return Task.CompletedTask; }
        public Task<string> GetEmailAsync(ApplicationUser user, CancellationToken ct) => Task.FromResult(user.Email);
        public Task<bool> GetEmailConfirmedAsync(ApplicationUser user, CancellationToken ct) => Task.FromResult(user.EmailConfirmed);
        public Task SetEmailConfirmedAsync(ApplicationUser user, bool confirmed, CancellationToken ct) { user.EmailConfirmed = confirmed; return Task.CompletedTask; }
        public Task<ApplicationUser> FindByEmailAsync(string normalizedEmail, CancellationToken ct) =>
            _db.Users.FirstOrDefaultAsync(u => u.Email.ToUpper() == normalizedEmail.ToUpper(), ct);
        public Task<string> GetNormalizedEmailAsync(ApplicationUser user, CancellationToken ct) => Task.FromResult(user.Email);
        public Task SetNormalizedEmailAsync(ApplicationUser user, string normalizedEmail, CancellationToken ct) => Task.CompletedTask;

        // IUserSecurityStampStore
        public Task SetSecurityStampAsync(ApplicationUser user, string stamp, CancellationToken ct) { user.SecurityStamp = stamp; return Task.CompletedTask; }
        public Task<string> GetSecurityStampAsync(ApplicationUser user, CancellationToken ct) => Task.FromResult(user.SecurityStamp);

        // IUserLockoutStore
        public Task<DateTimeOffset?> GetLockoutEndDateAsync(ApplicationUser user, CancellationToken ct) =>
            Task.FromResult<DateTimeOffset?>(user.LockoutEndDateUtc.HasValue
                ? new DateTimeOffset(DateTime.SpecifyKind(user.LockoutEndDateUtc.Value, DateTimeKind.Utc))
                : (DateTimeOffset?)null);
        public Task SetLockoutEndDateAsync(ApplicationUser user, DateTimeOffset? lockoutEnd, CancellationToken ct)
        {
            user.LockoutEndDateUtc = lockoutEnd?.UtcDateTime;
            return Task.CompletedTask;
        }
        public Task<int> IncrementAccessFailedCountAsync(ApplicationUser user, CancellationToken ct) => Task.FromResult(++user.AccessFailedCount);
        public Task ResetAccessFailedCountAsync(ApplicationUser user, CancellationToken ct) { user.AccessFailedCount = 0; return Task.CompletedTask; }
        public Task<int> GetAccessFailedCountAsync(ApplicationUser user, CancellationToken ct) => Task.FromResult(user.AccessFailedCount);
        public Task<bool> GetLockoutEnabledAsync(ApplicationUser user, CancellationToken ct) => Task.FromResult(user.LockoutEnabled);
        public Task SetLockoutEnabledAsync(ApplicationUser user, bool enabled, CancellationToken ct) { user.LockoutEnabled = enabled; return Task.CompletedTask; }

        // IUserPhoneNumberStore
        public Task SetPhoneNumberAsync(ApplicationUser user, string phoneNumber, CancellationToken ct) { user.PhoneNumber = phoneNumber; return Task.CompletedTask; }
        public Task<string> GetPhoneNumberAsync(ApplicationUser user, CancellationToken ct) => Task.FromResult(user.PhoneNumber);
        public Task<bool> GetPhoneNumberConfirmedAsync(ApplicationUser user, CancellationToken ct) => Task.FromResult(user.PhoneNumberConfirmed);
        public Task SetPhoneNumberConfirmedAsync(ApplicationUser user, bool confirmed, CancellationToken ct) { user.PhoneNumberConfirmed = confirmed; return Task.CompletedTask; }

        // IUserTwoFactorStore
        public Task SetTwoFactorEnabledAsync(ApplicationUser user, bool enabled, CancellationToken ct) { user.TwoFactorEnabled = enabled; return Task.CompletedTask; }
        public Task<bool> GetTwoFactorEnabledAsync(ApplicationUser user, CancellationToken ct) => Task.FromResult(user.TwoFactorEnabled);

        // IUserRoleStore (Identity 2 AspNetRoles / AspNetUserRoles)
        public async Task AddToRoleAsync(ApplicationUser user, string roleName, CancellationToken ct)
        {
            var role = await FindRoleAsync(roleName, ct) ?? throw new InvalidOperationException($"Role '{roleName}' does not exist.");
            _db.UserRoles.Add(new IdentityUserRoleRow { UserId = user.Id, RoleId = role.Id });
            await _db.SaveChangesAsync(ct);
        }

        public async Task RemoveFromRoleAsync(ApplicationUser user, string roleName, CancellationToken ct)
        {
            var role = await FindRoleAsync(roleName, ct);
            if (role == null) return;
            var rows = await _db.UserRoles.Where(r => r.UserId == user.Id && r.RoleId == role.Id).ToListAsync(ct);
            _db.UserRoles.RemoveRange(rows);
            await _db.SaveChangesAsync(ct);
        }

        public async Task<IList<string>> GetRolesAsync(ApplicationUser user, CancellationToken ct) =>
            await _db.UserRoles.Where(r => r.UserId == user.Id).Select(r => r.Role.Name).ToListAsync(ct);

        public async Task<bool> IsInRoleAsync(ApplicationUser user, string roleName, CancellationToken ct) =>
            await _db.UserRoles.AnyAsync(r => r.UserId == user.Id && r.Role.Name.ToUpper() == roleName.ToUpper(), ct);

        public async Task<IList<ApplicationUser>> GetUsersInRoleAsync(string roleName, CancellationToken ct) =>
            await _db.UserRoles.Where(r => r.Role.Name.ToUpper() == roleName.ToUpper()).Select(r => r.User).ToListAsync(ct);

        private Task<IdentityRoleRow> FindRoleAsync(string roleName, CancellationToken ct) =>
            _db.Roles.FirstOrDefaultAsync(r => r.Name.ToUpper() == roleName.ToUpper(), ct);

        // IUserClaimStore (Identity 2 AspNetUserClaims)
        public async Task<IList<Claim>> GetClaimsAsync(ApplicationUser user, CancellationToken ct)
        {
            var rows = await _db.UserClaims.Where(c => c.UserId == user.Id).ToListAsync(ct);
            return rows.Select(c => new Claim(c.ClaimType, c.ClaimValue)).ToList();
        }

        public async Task AddClaimsAsync(ApplicationUser user, IEnumerable<Claim> claims, CancellationToken ct)
        {
            foreach (var c in claims)
            {
                _db.UserClaims.Add(new IdentityUserClaimRow { UserId = user.Id, ClaimType = c.Type, ClaimValue = c.Value });
            }
            await _db.SaveChangesAsync(ct);
        }

        public async Task ReplaceClaimAsync(ApplicationUser user, Claim claim, Claim newClaim, CancellationToken ct)
        {
            var rows = await _db.UserClaims.Where(c => c.UserId == user.Id && c.ClaimType == claim.Type && c.ClaimValue == claim.Value).ToListAsync(ct);
            foreach (var row in rows)
            {
                row.ClaimType = newClaim.Type;
                row.ClaimValue = newClaim.Value;
            }
            await _db.SaveChangesAsync(ct);
        }

        public async Task RemoveClaimsAsync(ApplicationUser user, IEnumerable<Claim> claims, CancellationToken ct)
        {
            foreach (var c in claims)
            {
                var rows = await _db.UserClaims.Where(x => x.UserId == user.Id && x.ClaimType == c.Type && x.ClaimValue == c.Value).ToListAsync(ct);
                _db.UserClaims.RemoveRange(rows);
            }
            await _db.SaveChangesAsync(ct);
        }

        public async Task<IList<ApplicationUser>> GetUsersForClaimAsync(Claim claim, CancellationToken ct) =>
            await _db.UserClaims.Where(c => c.ClaimType == claim.Type && c.ClaimValue == claim.Value).Select(c => c.User).ToListAsync(ct);
    }
}