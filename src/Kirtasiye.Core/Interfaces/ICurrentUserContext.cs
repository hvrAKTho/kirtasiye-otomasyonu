using Kirtasiye.Core.Enums;

namespace Kirtasiye.Core.Interfaces;

public interface ICurrentUserContext
{
    int? UserId { get; }
    string DisplayName { get; }
    UserRole Role { get; }
    bool IsAdmin => Role == UserRole.Admin;
}
