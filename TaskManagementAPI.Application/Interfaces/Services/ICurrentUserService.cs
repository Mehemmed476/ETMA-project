using TaskManagementAPI.Domain.Enums;

namespace TaskManagementAPI.Application.Interfaces.Services;

public interface ICurrentUserService
{
    Guid? UserId { get; }
    Guid? WorkspaceId { get; }
    UserRole? Role { get; }
}