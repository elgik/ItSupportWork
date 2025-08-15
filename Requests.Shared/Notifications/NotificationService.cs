using Krost.EmailSending.Core;
using Krost.Net.Infrastructure.Emails;
using Krost.UI.Notifications;
using Krost.UI.Notifications.Database;
using Krost.UI.Notifications.Domain;
using Microsoft.Extensions.Configuration;
using Polly;
using Requests.Shared.Notifications.Dto;
using System.Text.RegularExpressions;

namespace Requests.Shared.Notifications
{
    // Partial из-за regex
    public partial class NotificationService(
        IUserNotificationTypeOptionsRepository notificationOptionsRepository,
        ICurrentUserRepository currentUserProvider,
        IAlertService alertService,
        IConfiguration configuration,
        IEmailQueueService emailQueueService,
        // TODO: Здесь должен быть интерфейс "отправить почту", который должен быть объявлен в этой сборке
        IExchangeEmailSendingService exchangeEmailSendingService) : INotificationService
    {
        public async Task NotifyAsync(NotifyRequestDto request)
        {
            // Отфильтровываем текущего юзера
            var filteredRequest = request.SendToCurrentUser || configuration.GetValue("UseStubs", false)
                ? request 
                : request with { Receivers = request.Receivers.Where(s => s.EmployeeId != currentUserProvider.GetId()) };

            var receiversIds = filteredRequest.Receivers.Select(s => s.EmployeeId);
            var receiversOptions = filteredRequest.NotificationTypeId.HasValue
                ? await notificationOptionsRepository.GetManyAsync(filteredRequest.NotificationTypeId.Value, receiversIds)
                : [];

            await EnqueueEmailAsync(filteredRequest, receiversOptions);

            await SendAlertAsync(filteredRequest, receiversOptions);
        }

        public async Task NotifyWithouQueueAsync(NotifyRequestDto request)
        {
            var filteredRequest = request.SendToCurrentUser || configuration.GetValue("UseStubs", false)
                ? request
                : request with
                {
                    Receivers = request.Receivers.Where(s => s.EmployeeId != currentUserProvider.GetId())
                };

            var receiversIds = filteredRequest.Receivers.Select(s => s.EmployeeId);
            var receiversOptions = filteredRequest.NotificationTypeId.HasValue
                ? await notificationOptionsRepository.GetManyAsync(filteredRequest.NotificationTypeId.Value, receiversIds)
                : [];

            await SendAlertAsync(filteredRequest, receiversOptions);

            await Policy
                .Handle<Exception>()
                .WaitAndRetryAsync(3, attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt)))
                .ExecuteAsync(async () => await SendEmailAsync(filteredRequest, receiversOptions));
        }

        private async Task EnqueueEmailAsync(NotifyRequestDto request, IEnumerable<UserNotificationTypeOptions> receiversOptions)
        {
            if (request.Email == null)
            {
                return;
            }

            var validEmailReceivers = request.Receivers
                .Where(s => !receiversOptions.Any(x => x.UserId == s.EmployeeId && !x.CanNotifyByEmail))
                .Where(s => IsEmail(s.Email))
                .Select(s => s.Email!)
                .Distinct();

            if (validEmailReceivers.Any())
            {
                var emailDto = new EmailDto(
                    request.Email.Subject,
                    request.Email.Body,
                    currentUserProvider.GetId(),
                    validEmailReceivers,
                    request.Email.Attachments.Select(s => new EmailAttachmentDto(s.FileName, s.Path)),
                    request.EntityType,
                    request.EntityId);

                await emailQueueService.EnqueueEmailAsync(emailDto);
            }
        }

        private async Task SendEmailAsync(NotifyRequestDto request, IEnumerable<UserNotificationTypeOptions> receiversOptions)
        {
            if (request.Email == null)
            {
                return;
            }

            var validEmailReceivers = request.Receivers
                .Where(s => !receiversOptions.Any(x => x.UserId == s.EmployeeId && !x.CanNotifyByEmail))
                .Where(s => IsEmail(s.Email))
                .Select(s => s.Email!)
                .Distinct();

            if (validEmailReceivers.Any())
            {
                var emailDto = new EmailDto(
                    request.Email.Subject,
                    request.Email.Body,
                    currentUserProvider.GetId(),
                    validEmailReceivers,
                    request.Email.Attachments.Select(s => new EmailAttachmentDto(s.FileName, s.Path)),
                    request.EntityType,
                    request.EntityId);

                await exchangeEmailSendingService.SendAsync(request.Email.Subject, request.Email.Body, validEmailReceivers, request.Email.Attachments.Select(s => (s.FileName, s.Content)));
            }
        }

        private async Task SendAlertAsync(NotifyRequestDto request, IEnumerable<UserNotificationTypeOptions> receiversOptions)
        {
            if (request.Alert == null)
            {
                return;
            }

            var validAlertReceivers = request.Receivers
                .Where(s => !receiversOptions.Any(x => x.UserId == s.EmployeeId && !x.CanNotifyByPopups))
                .Where(s => s.EmployeeId != default)
                .Select(s => s.EmployeeId)
                .Distinct();

            if (validAlertReceivers.Any())
            {
                var createRequest = new CreateAlertRequestDto(currentUserProvider.GetId(), validAlertReceivers, request.Alert.BodyText)
                {
                    NotificationTypeId = request.NotificationTypeId,
                    HeaderText = request.Alert.HeaderText,
                    SvgId = request.Alert.SvgId,
                    IsWithoutClosing = request.Alert.IsWithoutClosing,
                    BackgroundColorInHex = request.Alert.BackgroundColorInHex,
                    HeaderColorInHex = request.Alert.HeaderColorInHex,
                    ShowUntil = request.Alert.ShowUntil,
                    Buttons = request.Alert.Buttons,
                };

                await alertService.CreateAsync(createRequest);
            }
        }

        [GeneratedRegex(@"^[a-zA-Z0-9.!#$%&'*+-/=?^_`{|}~]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$", RegexOptions.IgnoreCase)]
        private static partial Regex EmailRegex();

        private static bool IsEmail(string? email)
            => email != null
            && EmailRegex().IsMatch(email);
    }
}
