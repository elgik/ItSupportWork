using Requests.Shared.Core;

namespace Requests.ItSupport.Domain.Timers
{
    public class TimerEvent : AggregateRoot
    {
        public int RequestId { get; set; }        

        public EmployeeOrGroup? Executor { get; private set; }

        public string OperationCode { get; private set; }

        public TimeSpan AccumulatedReactionTimeInTicks { get; private set; }

        public TimeSpan AccumulatedExecutionTimeInTicks { get; private set; }

#nullable disable
        private TimerEvent() { }
#nullable enable

        public TimerEvent(int requestId, EmployeeOrGroup? executor, string operationCode, TimeSpan reactionAccumulated, TimeSpan executionAccumulated)
        {
            RequestId = requestId;
            Executor = executor;
            OperationCode = operationCode;
            AccumulatedReactionTimeInTicks = reactionAccumulated;
            AccumulatedExecutionTimeInTicks = executionAccumulated;
        }
    }
}
