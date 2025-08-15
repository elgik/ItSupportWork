namespace Requests.Shared.AccessOptions
{
    public class AccessOptionDto
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string? Name { get; set; }

        public string? Value { get; set; }

        public int? ProgramId { get; set; }
    }
}
