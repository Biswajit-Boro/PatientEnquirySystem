using System;

namespace PatientEnquirySystem
{
    public sealed class ReplyRoutingInfo
    {
        public string ConversationId { get; set; }
        public Guid ReplyId { get; set; }
    }
}
