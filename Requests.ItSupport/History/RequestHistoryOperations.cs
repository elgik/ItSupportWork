namespace Requests.ItSupport.Application.History
{
    public static class RequestHistoryOperations
    {
        public const string CREATE = "create";

        public const string UPDATE_FROM_JOURNAL = "update_from_journal";

        public const string UPDATE_FROM_REGISTER = "update_from_register";

        public const string UPDATE_FROM_KANBAN = "update_from_kanban";

        public const string SEND = "sent";

        public const string EDIT = "edit";

        public const string RETURN_TO_WORK = "return_to_work";

        public const string REJECT = "reject";

        public const string EDIT_GRADE = "edit_grade";

        public const string DELETE = "delete";

        public const string COMPLETE = "complete";

        public const string CLOSE = "close";

        public const string TAKE_TO_WORK = "take_to_work";

        public const string APPROVE = "approve";

        public const string PAUSED = "pause";

        public const string RESPONSE_PENDING = "pause_until_response";

        public const string RESUME_EXECUTION = "resume_execution";

        public const string ADD_SOFTWARE_PROCUREMENT_APPROVING = "add_software_procurement_approving";

        public static readonly Dictionary<string, string> Translations = new()
        {
            { CREATE, "создана" },
            { SEND ,"отправлена" },
            { RETURN_TO_WORK,"возвращена в работу" },
            { REJECT,"отклонена" },
            { EDIT_GRADE,"отредактирована оценка" },
            { EDIT ,"была возвращена на редактирование" },
            { DELETE ,"удалена" },
            { COMPLETE ,"выполнена" },
            { CLOSE ,"закрыта" },
            { APPROVE, "согласована" },
            { PAUSED, "переведено в ожидание" },
            { RESPONSE_PENDING, "переведено в ожидание ответа" },
            { RESUME_EXECUTION, "возвращено из ожидания" },
            { ADD_SOFTWARE_PROCUREMENT_APPROVING, "запущена закупка нового" },
        };
    }
}
