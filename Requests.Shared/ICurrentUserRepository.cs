namespace Requests.Shared
{
    // TODO: Вероятно нужно будет потом заменить на какой-ибудь IdentityService и получать текущего юзера целиком
    public interface ICurrentUserRepository
    {
        public int GetId();

        public string? GetEmail();
    }
}
