namespace TestSystem.Core.Constants;

public static class HeaderNames
{
    // Заголовок, через который nginx передаёт сервисам идентификатор пользователя, проверенного в Auth.
    public const string UserId = "X-User-Id";
}
