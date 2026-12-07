using Kirtasiye.Core.Enums;

namespace Kirtasiye.Core.Interfaces;

public sealed class DefaultUserContext : ICurrentUserContext
{
    public int? UserId => null;
    public string DisplayName => "Varsayılan Yönetici";
    public UserRole Role => UserRole.Admin;
}
