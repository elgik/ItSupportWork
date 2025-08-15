using Requests.Shared.Core;

namespace Requests.Shared.KrostObjects
{
    public class KrostObject : IEntity
    {
        public int Id { get; private set; }

        public string? Name { get; private set; }

        public string? Code { get; private set; }

        public string? Address { get; private set; }

        protected KrostObject() { }
    }
}
