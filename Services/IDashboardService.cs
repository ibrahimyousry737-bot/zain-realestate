using System.Threading;
using System.Threading.Tasks;
using Zain_Elhilaly.DTOs;

namespace Zain_Elhilaly.Services
{
    public interface IDashboardService
    {
        Task<DashboardDataDto> GetDashboardDataAsync(CancellationToken cancellationToken = default);
        Task ClearCacheAsync();
    }
}

