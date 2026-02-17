using Purrse.Core.DTOs;

namespace Purrse.Core.Interfaces.Services;

public interface IDashboardService
{
    Task<DashboardResponse> GetDashboardAsync(Guid userId);
}
