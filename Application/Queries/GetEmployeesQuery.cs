using System;
using MediatR;
using Shared.DataTransferObjects;

namespace Application.Queries;

public sealed record GetEmployeesQuery(bool TrackChanges) : IRequest<IEnumerable<EmployeeDto>>;