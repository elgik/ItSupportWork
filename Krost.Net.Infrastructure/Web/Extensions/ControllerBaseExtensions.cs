using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Net.Http.Headers;
using System.Text;

namespace Krost.Net.Infrastructure.Web.Extensions
{
    public static class ControllerBaseExtensions
    {
        public static FileResult MakeFileResponse(this ControllerBase controller, byte[] fileBytes, string fileName)
            => MakeFileResponsePrivate(controller, fileName, contentType => controller.File(fileBytes, contentType));

        public static FileResult MakeFileResponse(this ControllerBase controller, Stream fileStream, string fileName)
            => MakeFileResponsePrivate(controller, fileName, contentType => controller.File(fileStream, contentType));

        public static IActionResult MakeBase64Response(this ControllerBase controller, string json)
        {
            var bytes = Encoding.UTF8.GetBytes(json);
            return controller.Ok(Convert.ToBase64String(bytes));
        }

        private static FileResult MakeFileResponsePrivate(ControllerBase controller, string fileName, Func<string, FileResult> resultProducer)
        {
            var contentDisposition = new ContentDispositionHeaderValue("inline");
            contentDisposition.SetHttpFileName(fileName);
            controller.Response.Headers[HeaderNames.ContentDisposition] = contentDisposition.ToString();

            var contentTypeProvider = new FileExtensionContentTypeProvider();
            contentTypeProvider.TryGetContentType(fileName, out var contentType);

            return resultProducer(contentType ?? "application/octet-stream");
        }
    }
}
