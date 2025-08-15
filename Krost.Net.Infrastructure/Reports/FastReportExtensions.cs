using FastReport;
using FastReport.Export;
using FastReport.Export.OoXML;
using FastReport.Export.Pdf;

namespace Krost.Net.Infrastructure.Reports
{
    public static class FastReportExtensions
    {
        public static void ApplyPicturesFix(this Report report)
        {
            var reportPictures = report.AllObjects
                .Cast<object>()
                .Select(s => s as PictureObject)
                .Where(picture => picture != null && !picture.Name.StartsWith("img"));

            foreach (var picture in reportPictures)
            {
                picture!.Image = Properties.Resource1.KROST;
            }
        }

        public static void AddParameters(this Report report, params (string Name, object Value)[] parameters)
        {
            foreach (var (Name, Value) in parameters)
            {
                report.SetParameterValue(Name, Value);
            }
        }

        public static byte[] ExportToByteArray(this Report report, ExportBase exportType)
        {
            using var memoryStream = new MemoryStream();

            report.Export(exportType, memoryStream);

            return memoryStream.ToArray();
        }

        public static MemoryStream Export(this Report report, ExportBase exportType)
        {
            var memoryStream = new MemoryStream();
            report.Export(exportType, memoryStream);

            return memoryStream;
        }

        public static MemoryStream ExportToPdf(this Report report)
        {
            using var exportType = new PDFExport();
            return report.Export(exportType);
        }

        public static MemoryStream ExportToExcel(this Report report)
        {
            using var exportType = new Excel2007Export();
            return report.Export(exportType);
        }

        public static byte[] ExportToPdfByteArray(this Report report)
        {
            using var exportType = new PDFExport();
            return report.ExportToByteArray(exportType);
        }

        public static byte[] ExportToExcelByteArray(this Report report)
        {
            using var exportType = new Excel2007Export();
            return report.ExportToByteArray(exportType);
        }

        public static void PrepareOrThrow(this Report report)
        {
            if (!report.Prepare())
            {
                throw new InvalidOperationException("Произошла ошибка при подготовке отчёта");
            }
        }

        public static void RegisterData<T>(this Report report, T data, string name)
        {
            report.RegisterData(new List<T> { data }, name);
        }
    }
}
