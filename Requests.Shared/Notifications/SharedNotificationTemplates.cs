using Requests.Shared.Employee;

namespace Requests.Shared.Notifications
{
    public record class ServiceDeskCommonLink(LinkSectionEnum? Section, LinkActionEnum? Action = null, LinkPageTypeEnum? Page = null, int? Id = null);

    public static class SharedNotificationTemplates
    {
        public const string ApplicationName = "Портал КРОСТ";

        public static string WrapBody(string body)
            => @$"
            <html>
                <body>
                    <style>{CommonStyles}</style>

                    {body}

                    <p>{ApplicationName}</p>
                </body>
            </html>
            ";

        public static string CommonStyles
            => $@"
            p {{
                font-size: 13.5pt !important;
            }}

            blockquote {{
                border-left: 1px solid #dfe1e6 !important;
                padding-left: 20px !important;
            }}
            ";

        // TODO: актуализировать существующие шаблоны, использовать там общие методы
        public static string GetEmployeeFullInfoString(IEmployee? employee)
        {
            if (employee == null)
            {
                return string.Empty;
            }

            var namePart = string.Join(" ", [employee.Surname, employee.Name, employee.FatherName]);
            var workPlacePart = string.Join(" ", [employee.LevelTwoName, employee.LevelThreeName, employee.LevelFourName]);

            return $"{namePart}, {workPlacePart}, {employee.Position}";
        }        

        public static (string Text, string Url) GetOpenCardButton(int requestId, LinkSectionEnum section, LinkPageTypeEnum? pageType)
            => new("Открыть заявку", SharedNotificationTemplates.GetUniversalLink(new(section, LinkActionEnum.OpenPanel, pageType, requestId)));

        public static string GetNumberDateString(int number, DateTime date)
            => $"№{number} от {date:dd.MM.yyyy}";

        public static string GetNumberDateAnchor(int id, int number, DateTime date, LinkSectionEnum section, LinkPageTypeEnum? pageType = null)
        {
            var href = GetUniversalLink(new(section, LinkActionEnum.OpenPanel, pageType, id));

            return @$"<a href=""{href}"">{GetNumberDateString(number, date)}</a>";
        }

        public static string GetServiceSubjectString(string? serviceName, string? subject)
            => $"{serviceName}, тема: {subject}";

        public static string GetUniversalLink(ServiceDeskCommonLink options)
        {
            var (section, action, page, id) = options;

            var sectionText = section.HasValue
                ? $"&section={(int)section}"
                : string.Empty;
            var actionText = action.HasValue
                ? $"&action={(int)action}"
                : string.Empty;
            var idText = action.HasValue
                ? $"&id={id}"
                : string.Empty;
            var pageText = page.HasValue
                ? $"&page={(int)page}"
                : string.Empty;

            return $"https://erp.krost.net/app/ServiceDesk/ServiceDesk?type=ul"
                + sectionText
                + actionText
                + idText
                + pageText;
        }
    }
}
