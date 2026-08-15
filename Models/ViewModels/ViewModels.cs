namespace LuxiraEmployeeAssistant.Models.ViewModels
{
    public class ChatMessageViewModel
    {
        public long Id { get; set; }
        public string Sender { get; set; } = "user"; // "user" or "ai"
        public string Text { get; set; } = string.Empty;
        public string Time { get; set; } = string.Empty;
    }

    public class KnowledgeItemViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string LastUpdate { get; set; } = string.Empty;
        public string Status { get; set; } = "منشور";
    }

    public class KnowledgeSourceStatViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string Subtext { get; set; } = string.Empty;
        public string IconName { get; set; } = string.Empty;
        public string IconBg { get; set; } = string.Empty;
    }

    public class KnowledgeSourceViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string TypeIcon { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string CategoryIcon { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Flag { get; set; } = string.Empty;
        public string Status { get; set; } = "active";
        public string StatusText { get; set; } = "نشط";
        public string LastUpdateDate { get; set; } = string.Empty;
        public string LastUpdateTime { get; set; } = string.Empty;
        public string CreatedDate { get; set; } = string.Empty;
        public string CreatedTime { get; set; } = string.Empty;
    }

    public class RolePermissionViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string IconBg { get; set; } = string.Empty;
        public int MembersCount { get; set; }
        public string ViewPermission { get; set; } = "allow"; // allow, partial, deny
        public string AddPermission { get; set; } = "allow";
        public string EditPermission { get; set; } = "allow";
        public string DeletePermission { get; set; } = "allow";
        public string PublishPermission { get; set; } = "allow";
        public string Status { get; set; } = "active";
    }

    public class UnansweredQuestionViewModel
    {
        public int Id { get; set; }
        public string Question { get; set; } = string.Empty;
        public string Store { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Flag { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
        public string Time { get; set; } = string.Empty;
        public int Attempts { get; set; }
        public string Priority { get; set; } = "متوسطة"; // عالية, متوسطة, منخفضة
        public string Status { get; set; } = "غير مجابة";
    }

    public class AnsweredReviewViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string Question { get; set; } = string.Empty;
        public string Store { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Flag { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string EmployeeAvatar { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
        public string Time { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string StatusType { get; set; } = "approved"; // approved, pending, warning
        public int Rating { get; set; } = 5;
    }

    public class UsageStatViewModel
    {
        public string Title { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string Change { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string IconWrapper { get; set; } = string.Empty;
    }

    public class UsageHistoryViewModel
    {
        public int Id { get; set; }
        public string DateTime { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string EmployeeAvatar { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string Flag { get; set; } = string.Empty;
        public string Store { get; set; } = string.Empty;
        public string RequestType { get; set; } = string.Empty;
        public string RequestTypeStyle { get; set; } = string.Empty;
        public string QuestionCount { get; set; } = string.Empty;
        public string Accuracy { get; set; } = string.Empty;
        public string ResponseTime { get; set; } = string.Empty;
        public int Rating { get; set; } = 5;
    }
}
