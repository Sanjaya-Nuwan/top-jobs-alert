using MediatR;
using TopJobsAlert.Application.DTOs;

namespace TopJobsAlert.Application.Features.Categories.Queries;

public record GetAllCategoriesQuery : IRequest<IReadOnlyList<CategoryDto>>;

public record GetAllFiltersQuery : IRequest<IReadOnlyList<FilterDto>>;
