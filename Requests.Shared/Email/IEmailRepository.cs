namespace Requests.Shared.Email
{
    public interface IEmailRepository
    {
        public Task CreateAsync(Email email);

        public Task<IEnumerable<Email>> GetManyForProcessing();
    }
}
