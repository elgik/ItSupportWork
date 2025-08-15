using DevExtreme.AspNet.Data;

namespace Requests.ItSupport.Application.Web.Read
{
    public class GetRegisterGridItemsFilterDto
    {
        public required DataSourceLoadOptionsBase LoadOptions { get; set; }

        public DateTime PeriodStart { get; set; }

        public DateTime PeriodEnd { get; set; }

        public bool WithArchived { get; set; }
    }
}
