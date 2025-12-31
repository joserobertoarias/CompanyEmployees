using System;

namespace Shared.DataTransferObjects;

public record EmployeeDto
{
    public Guid EmployeeId { get; init; }
    public string? Name { get; init; }
    public int Age { get; init; }
    public string? Position { get; init; }
    public Guid CompanyId { get; init; }

}
