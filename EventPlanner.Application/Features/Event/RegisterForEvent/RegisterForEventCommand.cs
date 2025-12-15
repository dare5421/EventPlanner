using System;
using MediatR;

namespace EventPlanner.Application.Features.Event.RegisterForEvent;

public class RegisterForEventCommand : IRequest<Guid>
{  
    public Guid EventId { get; set; }
}
