using HotelBooking.Api.DTOs;
using System.Threading.Tasks;

namespace HotelBooking.Api.Services.DashboardService
{
    public interface IDashboardService
    {
        Task<DashboardSummaryResponse> GetSummaryAsync();
        Task<DashboardBookingsResponse> GetBookingsAsync();
    }
}
