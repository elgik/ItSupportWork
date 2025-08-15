using Requests.Shared.Core;

namespace Requests.Shared.Common
{
    public class RequestGrade : ValueObject
    {
        public GradeEnum Id { get; set; }

        public string Commentary { get; set; }

#nullable disable
        private RequestGrade() { }
#nullable enable

        public RequestGrade(GradeEnum grade, string commentary)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(commentary);

            Id = grade;
            Commentary = commentary;
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Id;
            yield return Commentary;
        }
    }
}
