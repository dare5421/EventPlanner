using System;
using EventPlanner.Application.Exceptions;
using EventPlanner.Application.Interfaces;
using EventPlanner.Domain.Entities;
using EventPlanner.Domain.Repositories;
using MediatR;

namespace EventPlanner.Application.Features.Event.RegisterForEvent;

public class RegisterForEventCommandHandler : IRequestHandler<RegisterForEventCommand, Guid>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IEventRepository _eventRepository;
    private readonly IRegistrationRepository _registrationRepository;
    public RegisterForEventCommandHandler(
        ICurrentUserService currentUserService,
        IEventRepository eventRepository,
        IRegistrationRepository registrationRepository)
    {
        _currentUserService = currentUserService;
        _eventRepository = eventRepository;
        _registrationRepository = registrationRepository;
    }
    public async Task<Guid> Handle(RegisterForEventCommand request, CancellationToken cancellationToken)
    {
        // 1. Ensure the user is authenticated
        var userId = _currentUserService.GetCurrentUserId();
        if (userId == null)
        {
            throw new UnauthorizedException("User is not authenticated.");
        }

        // 2. Check if the event exists and Creator can't register for their own event
        var currentEvent = await _eventRepository.GetByIdAsync(request.EventId);
        if (currentEvent == null)
        {
            throw new NotFoundException("Event not found.");
        }
        if (currentEvent.CreatorId == userId)
        {
            throw new InvalidOperationException("Event creators cannot register for their own events.");
        }

        // 3. Participation Check
        var isRegistered = await _registrationRepository.IsUserRegisteredAsync(request.EventId, userId.Value);
        if (isRegistered)
        {
            throw new InvalidOperationException("User is already registered for this event.");
        }

        // 4. Create and save the entity
        var registration = new Registration(Guid.NewGuid(), userId.Value, request.EventId);
        var registrationId = await _registrationRepository.AddAsync(registration);
        
        // 5. Return the registration ID
        return registrationId;

    }
}
