using Requests.Shared.AccessOptions;
using System.Security.Claims;

namespace Requests.ItSupport.Api.Authentication
{
    public static class AccessOptionsToClaimsMapper
    {
        public static IEnumerable<Claim> Map(IEnumerable<AccessOptionDto> accessOptions)
            => accessOptions.SelectMany(MapOption);

        private static IEnumerable<Claim> MapOption(AccessOptionDto option) => option switch
        {
            //{ ProgramId: KrostProgramsIds.COPY_CENTER, Name: "КЦ" } => [new Claim(ClaimTypes.Role, "CopyCenterWorker")],
            //{ ProgramId: KrostProgramsIds.DOCUMENT_MANAGEMENT, Name: "Разработчик" } => [new Claim(ClaimTypes.Role, "Developer")],
            //{ ProgramId: KrostProgramsIds.HELP_DESK, Name: "FilesRemoteDownload" } => [new Claim("KrostOption", "FilesRemoteDownload")],
            _ => [],
        };
    }
}
