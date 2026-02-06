using System;

namespace PatientEnquirySystem
{
    public static class ConversationCoordinator
    {
        public static void HandleTelegramMessage(string chatId, string text)
        {
            // Defensive normalisation
            if (string.IsNullOrWhiteSpace(text))
            {
                TelegramSender.Send(
                    chatId,
                    "Empty message received. Please try again."
                );
                return;
            }

            text = text.Trim();

            // Step 1: Check if this chat already has an open issue
            var existingIssue = IssueRepository.GetOpenIssueByConversation(chatId);

            // -------------------------------
            // FIRST PHASE — PATIENT ID
            // -------------------------------
            if (existingIssue == null)
            {
                if (!PatientIdValidator.IsValid(text))
                {
                    TelegramSender.Send(
                        chatId,
                        "Invalid Patient ID. Please enter a valid Patient ID."
                    );
                    return;
                }

                // Create pending issue (no issue text yet)
                IssueRepository.CreatePendingIssue(
                    patientId: text,
                    channel: "TELEGRAM",
                    conversationId: chatId
                );

                TelegramSender.Send(
                    chatId,
                    "Patient ID accepted. Please describe your issue."
                );

                return;
            }

            // -------------------------------
            // SECOND PHASE — ISSUE TEXT
            // -------------------------------
            try
            {
                IssueRepository.FinalizeIssue(
                    issueId: existingIssue.IssueId,
                    issueText: text
                );
            }
            catch (InvalidOperationException)
            {
                // Issue already finalised (duplicate message / retry)
                TelegramSender.Send(
                    chatId,
                    "Your issue has already been recorded. Please wait for a response."
                );
                return;
            }

            TelegramSender.Send(
                chatId,
                "Thank you. Your issue has been recorded. A medical staff member will respond."
            );
        }
    }
}
