using MediatR;
using TopJobsAlert.Application.DTOs;

namespace TopJobsAlert.Application.Features.Triggers.Commands;

public record CreateTriggerCommand(
    Guid UserId,
    string Name,
    List<int> CategoryIds,
    List<int> FilterIds,
    string Frequency) : IRequest<TriggerDto>;
