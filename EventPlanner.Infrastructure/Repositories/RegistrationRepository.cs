using System;
using EventPlanner.Application.Interfaces;
using EventPlanner.Domain.Entities;
using EventPlanner.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EventPlanner.Infrastructure.Repositories;

public class RegistrationRepository : IRegistrationRepository
{
    private readonly ApplicationDbContext _dbContext;

    public RegistrationRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Guid> AddAsync(Registration registration)
    {
        await _dbContext.Registrations.AddAsync(registration);
        await _dbContext.SaveChangesAsync();
        return registration.Id;
    }

    public async Task<bool> IsUserRegisteredAsync(Guid eventId, Guid userId)
    {
        return await _dbContext.Registrations.AnyAsync(
            r => r.EventId == eventId
            && r.UserId == userId
        );        
    }
}
