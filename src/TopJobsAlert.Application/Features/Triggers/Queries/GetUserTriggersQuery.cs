using MediatR;
using TopJobsAlert.Application.DTOs;

namespace TopJobsAlert.Application.Features.Triggers.Queries;

public record GetUserTriggersQuery(Guid UserId) : IRequest<IReadOnlyList<TriggerDto>>;
