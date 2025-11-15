using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Zain_Elhilaly.Data;
using Zain_Elhilaly.DTOs;
using Zain_Elhilaly.Models;

namespace Zain_Elhilaly.Services
{
    public class DashboardService : IDashboardService
    {
        private const string DashboardCacheKey = "admin-dashboard-cache";
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMemoryCache _cache;
        private readonly ILogger<DashboardService> _logger;

        public DashboardService(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IMemoryCache cache,
            ILogger<DashboardService> logger)
        {
            _context = context;
            _userManager = userManager;
            _cache = cache;
            _logger = logger;
        }

        public async Task<DashboardDataDto> GetDashboardDataAsync(CancellationToken cancellationToken = default)
        {
            if (_cache.TryGetValue<DashboardDataDto>(DashboardCacheKey, out var cachedData))
            {
                return cachedData;
            }

            try
            {
                var now = DateTime.UtcNow;
                var monthStart = new DateTime(now.Year, now.Month, 1);

                var data = new DashboardDataDto
                {
                    Summary = await BuildSummaryAsync(monthStart, cancellationToken),
                    PropertiesByType = await BuildPropertiesByTypeAsync(cancellationToken),
                    PropertiesByStatus = await BuildPropertiesByStatusAsync(cancellationToken),
                    RecentProperties = await BuildRecentPropertiesAsync(cancellationToken),
                    RecentContacts = await BuildRecentContactsAsync(cancellationToken)
                };

                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(5))
                    .SetSlidingExpiration(TimeSpan.FromMinutes(2));

                _cache.Set(DashboardCacheKey, data, cacheOptions);

                return data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to build dashboard data");
                throw;
            }
        }

        public Task ClearCacheAsync()
        {
            _cache.Remove(DashboardCacheKey);
            return Task.CompletedTask;
        }

        private async Task<DashboardSummaryDto> BuildSummaryAsync(DateTime monthStart, CancellationToken cancellationToken)
        {
            var propertyQuery = _context.Properties.AsNoTracking();

            var totalProperties = await propertyQuery.CountAsync(cancellationToken);
            var readyProperties = await propertyQuery.CountAsync(p => p.Status == "Ready", cancellationToken);
            var underConstruction = await propertyQuery.CountAsync(p => p.Status == "Under Construction", cancellationToken);
            var offPlan = await propertyQuery.CountAsync(p => p.Status == "OffPlan", cancellationToken);
            var newThisMonth = await propertyQuery.CountAsync(p => p.CreatedDate >= monthStart, cancellationToken);
            var averagePrice = await propertyQuery.AverageAsync(p => (decimal?)p.Price, cancellationToken);

            var totalDevelopers = await _context.Developers.AsNoTracking().CountAsync(cancellationToken);
            var totalUsers = await _userManager.Users.CountAsync(cancellationToken);
            var totalFavorites = await _context.Favorites.AsNoTracking().CountAsync(cancellationToken);
            var totalReviews = await _context.Reviews.AsNoTracking().CountAsync(cancellationToken);

            return new DashboardSummaryDto
            {
                TotalProperties = totalProperties,
                ReadyProperties = readyProperties,
                UnderConstructionProperties = underConstruction,
                OffPlanProperties = offPlan,
                NewPropertiesThisMonth = newThisMonth,
                AveragePropertyPrice = Math.Round(averagePrice ?? 0m, 2),
                TotalDevelopers = totalDevelopers,
                TotalUsers = totalUsers,
                TotalFavorites = totalFavorites,
                TotalReviews = totalReviews,
                GeneratedAt = DateTime.UtcNow
            };
        }

        private async Task<IReadOnlyList<DashboardChartItemDto>> BuildPropertiesByTypeAsync(CancellationToken cancellationToken)
        {
            return await _context.Properties
                .AsNoTracking()
                .GroupBy(p => p.Type)
                .Select(g => new DashboardChartItemDto
                {
                    Label = g.Key,
                    Value = g.Count()
                })
                .OrderByDescending(x => x.Value)
                .ToListAsync(cancellationToken);
        }

        private async Task<IReadOnlyList<DashboardChartItemDto>> BuildPropertiesByStatusAsync(CancellationToken cancellationToken)
        {
            return await _context.Properties
                .AsNoTracking()
                .GroupBy(p => p.Status)
                .Select(g => new DashboardChartItemDto
                {
                    Label = g.Key,
                    Value = g.Count()
                })
                .OrderByDescending(x => x.Value)
                .ToListAsync(cancellationToken);
        }

        private async Task<IReadOnlyList<DashboardRecentPropertyDto>> BuildRecentPropertiesAsync(CancellationToken cancellationToken)
        {
            return await _context.Properties
                .AsNoTracking()
                .Include(p => p.Developer)
                .OrderByDescending(p => p.CreatedDate)
                .Take(10)
                .Select(p => new DashboardRecentPropertyDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Location = p.Location,
                    Status = p.Status,
                    Type = p.Type,
                    Price = p.Price,
                    CreatedDate = p.CreatedDate,
                    DeveloperName = p.Developer != null ? p.Developer.Name : string.Empty
                })
                .ToListAsync(cancellationToken);
        }

        private async Task<IReadOnlyList<DashboardRecentContactDto>> BuildRecentContactsAsync(CancellationToken cancellationToken)
        {
            return await _context.Contacts
                .AsNoTracking()
                .OrderByDescending(c => c.SubmittedAt)
                .Take(10)
                .Select(c => new DashboardRecentContactDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Email = c.Email,
                    Subject = c.Subject,
                    SubmittedAt = c.SubmittedAt,
                    IsUnread = !c.IsRead
                })
                .ToListAsync(cancellationToken);
        }
    }
}

