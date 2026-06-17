using HotelBooking.Api.DTOs;
using HotelBooking.Api.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IReservationsService
{
    Task<List<ReservationResponse>> GetAllAsync();
    Task<List<ReservationResponse>> GetByGuestAsync(Guid authUserId);
    Task<ReservationResponse?> GetByIdAsync(Guid id);
    Task<(ReservationResponse? Result, string? Error)> CreateAsync(Guid authUserId, CreateReservationRequest req);
    Task<ReservationResponse?> UpdateAsync(Guid id, UpdateReservationRequest req);
    Task<ReservationResponse?> SetStatusAsync(Guid id, ReservationStatus status);
}