namespace Requests.ItSupport.Domain.KrostObjects
{
    public interface IKrostObjectRepository
    {
        public Task<KrostObject> GetOrThrowAsync(int id);
    }
}
