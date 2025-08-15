using Microsoft.AspNetCore.Mvc;

namespace Requests.ItSupport.Api.Controllers
{
    public class ReportController : ControllerBase
    {
        [HttpGet("reports/specification")]
        public async Task GetSpecificationReportAsync()
            => throw new NotImplementedException();

        [HttpGet("reports/erp-one-s-report")]
        public async Task GetErp1CReportAsync()
            => throw new NotImplementedException();

        [HttpGet("reports/register-full")]
        public async Task GetRegisterFullReportAsync()
            => throw new NotImplementedException();
    }
}
