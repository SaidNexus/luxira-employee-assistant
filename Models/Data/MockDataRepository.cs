using LuxiraEmployeeAssistant.Models.ViewModels;

namespace LuxiraEmployeeAssistant.Models.Data
{
    public static class MockDataRepository
    {
        public static List<ChatMessageViewModel> GetInitialMessages()
        {
            return new List<ChatMessageViewModel>
            {
                new ChatMessageViewModel
                {
                    Id = 1,
                    Sender = "user",
                    Text = "ما هي مدة توصيل الطلبات إلى ليبيا؟",
                    Time = "10:30 ص"
                },
                new ChatMessageViewModel
                {
                    Id = 2,
                    Sender = "ai",
                    Text = "مدة توصيل الطلبات إلى ليبيا هي من 2 إلى 5 أيام عمل من تاريخ شحن الطلب، وقد تختلف المدة حسب المدينة وظروف شركة الشحن.",
                    Time = "10:30 ص"
                }
            };
        }

        public static List<KnowledgeItemViewModel> GetKnowledgeData()
        {
            return new List<KnowledgeItemViewModel>
            {
                new KnowledgeItemViewModel { Id = 1, Title = "سياسة الاستبدال والاسترجاع", Category = "سياسات", Country = "جميع الدول", LastUpdate = "2024-05-20", Status = "منشور" },
                new KnowledgeItemViewModel { Id = 2, Title = "اعتراضات السعر - الردود المقترحة", Category = "مبيعات", Country = "جميع الدول", LastUpdate = "2024-05-18", Status = "منشور" },
                new KnowledgeItemViewModel { Id = 3, Title = "معلومات الشحن - ليبيا", Category = "شحن", Country = "ليبيا", LastUpdate = "2024-05-17", Status = "منشور" },
                new KnowledgeItemViewModel { Id = 4, Title = "مواصفات المنتج X", Category = "منتجات", Country = "جميع الدول", LastUpdate = "2024-05-16", Status = "منشور" },
                new KnowledgeItemViewModel { Id = 5, Title = "العروض الحالية - مايو 2024", Category = "عروض", Country = "جميع الدول", LastUpdate = "2024-05-15", Status = "منشور" }
            };
        }

        public static (List<KnowledgeSourceStatViewModel> stats, List<KnowledgeSourceViewModel> sources) GetKnowledgeSources()
        {
            var stats = new List<KnowledgeSourceStatViewModel>
            {
                new KnowledgeSourceStatViewModel { Id = "total", Title = "إجمالي المصادر", Value = "236", Subtext = "مصدر", IconName = "file-text", IconBg = "bg-teal-50 text-[#00a896]" },
                new KnowledgeSourceStatViewModel { Id = "active", Title = "نشطة", Value = "198", Subtext = "83.9%", IconName = "check", IconBg = "bg-emerald-50 text-emerald-500" },
                new KnowledgeSourceStatViewModel { Id = "review", Title = "قيد المراجعة", Value = "22", Subtext = "9.3%", IconName = "clock", IconBg = "bg-amber-50 text-amber-500" },
                new KnowledgeSourceStatViewModel { Id = "inactive", Title = "غير نشطة", Value = "16", Subtext = "6.8%", IconName = "x", IconBg = "bg-rose-50 text-rose-500" }
            };

            var sources = new List<KnowledgeSourceViewModel>
            {
                new KnowledgeSourceViewModel { Id = 1, Name = "سياسة الشحن والتوصيل - ليبيا", Version = "الإصدار 2.1", Type = "سياسة", TypeIcon = "shield", Category = "الشحن والتوصيل", CategoryIcon = "truck", Country = "ليبيا", Flag = "🇱🇾", Status = "active", StatusText = "نشط", LastUpdateDate = "15/01/2024", LastUpdateTime = "02:15 م", CreatedDate = "27/05/2024", CreatedTime = "10:24 ص" },
                new KnowledgeSourceViewModel { Id = 2, Name = "سياسة الدفع والاسترجاع", Version = "الإصدار 1.8", Type = "سياسة", TypeIcon = "shield", Category = "الدفع والاسترجاع", CategoryIcon = "credit-card", Country = "ليبيا", Flag = "🇱🇾", Status = "active", StatusText = "نشط", LastUpdateDate = "12/02/2024", LastUpdateTime = "11:30 ص", CreatedDate = "26/05/2024", CreatedTime = "09:12 ص" },
                new KnowledgeSourceViewModel { Id = 3, Name = "دليل المنتجات والمقاسات", Version = "الإصدار 3.0", Type = "دليل", TypeIcon = "book-open", Category = "المنتجات", CategoryIcon = "package", Country = "ليبيا", Flag = "🇱🇾", Status = "review", StatusText = "قيد المراجعة", LastUpdateDate = "10/03/2024", LastUpdateTime = "09:20 ص", CreatedDate = "25/05/2024", CreatedTime = "04:45 م" },
                new KnowledgeSourceViewModel { Id = 4, Name = "سياسة الشحن والتوصيل - تركيا", Version = "الإصدار 1.5", Type = "سياسة", TypeIcon = "shield", Category = "الشحن والتوصيل", CategoryIcon = "truck", Country = "تركيا", Flag = "🇹🇷", Status = "active", StatusText = "نشط", LastUpdateDate = "05/04/2024", LastUpdateTime = "03:40 م", CreatedDate = "24/05/2024", CreatedTime = "01:15 م" },
                new KnowledgeSourceViewModel { Id = 5, Name = "إرشادات خدمة العملاء", Version = "الإصدار 2.3", Type = "إجراء", TypeIcon = "settings", Category = "الدعم", CategoryIcon = "headphones", Country = "العراق", Flag = "🇮🇶", Status = "active", StatusText = "نشط", LastUpdateDate = "20/04/2024", LastUpdateTime = "10:10 ص", CreatedDate = "23/05/2024", CreatedTime = "11:22 ص" },
                new KnowledgeSourceViewModel { Id = 6, Name = "سياسة العروض والخصومات", Version = "الإصدار 1.2", Type = "سياسة", TypeIcon = "shield", Category = "العروض والخصومات", CategoryIcon = "tag", Country = "ليبيا", Flag = "🇱🇾", Status = "inactive", StatusText = "غير نشط", LastUpdateDate = "25/04/2024", LastUpdateTime = "01:50 م", CreatedDate = "22/05/2024", CreatedTime = "06:30 م" },
                new KnowledgeSourceViewModel { Id = 7, Name = "إجراءات الاستبدال والاسترجاع", Version = "الإصدار 2.0", Type = "إجراء", TypeIcon = "settings", Category = "الاستبدال والاسترجاع", CategoryIcon = "refresh-cw", Country = "ليبيا", Flag = "🇱🇾", Status = "active", StatusText = "نشط", LastUpdateDate = "30/04/2024", LastUpdateTime = "12:30 م", CreatedDate = "21/05/2024", CreatedTime = "09:05 ص" },
                new KnowledgeSourceViewModel { Id = 8, Name = "دليل طرق الدفع في تركيا", Version = "الإصدار 1.0", Type = "دليل", TypeIcon = "book-open", Category = "الدفع", CategoryIcon = "credit-card", Country = "تركيا", Flag = "🇹🇷", Status = "review", StatusText = "قيد المراجعة", LastUpdateDate = "05/05/2024", LastUpdateTime = "09:45 ص", CreatedDate = "20/05/2024", CreatedTime = "03:18 م" }
            };

            return (stats, sources);
        }

        public static List<RolePermissionViewModel> GetRolesPermissions()
        {
            return new List<RolePermissionViewModel>
            {
                new RolePermissionViewModel
                {
                    Id = 1,
                    Title = "مدير النظام",
                    Description = "سيطرة كاملة على جميع مصادر المعرفة",
                    Icon = "shield-check",
                    IconBg = "text-purple-600 bg-purple-50 border-purple-200",
                    MembersCount = 8,
                    ViewPermission = "allow",
                    AddPermission = "allow",
                    EditPermission = "allow",
                    DeletePermission = "allow",
                    PublishPermission = "allow",
                    Status = "active"
                },
                new RolePermissionViewModel
                {
                    Id = 2,
                    Title = "مدير المعرفة",
                    Description = "إدارة وتحديث مصادر المعرفة والمراجعة",
                    Icon = "book-open",
                    IconBg = "text-sky-600 bg-sky-50 border-sky-200",
                    MembersCount = 5,
                    ViewPermission = "allow",
                    AddPermission = "allow",
                    EditPermission = "allow",
                    DeletePermission = "deny",
                    PublishPermission = "allow",
                    Status = "active"
                },
                new RolePermissionViewModel
                {
                    Id = 3,
                    Title = "محرر معرفة",
                    Description = "إضافة وتعديل المحتوى وإرساله للمراجعة",
                    Icon = "edit-3",
                    IconBg = "text-emerald-600 bg-emerald-50 border-emerald-200",
                    MembersCount = 12,
                    ViewPermission = "allow",
                    AddPermission = "allow",
                    EditPermission = "partial",
                    DeletePermission = "deny",
                    PublishPermission = "allow",
                    Status = "active"
                },
                new RolePermissionViewModel
                {
                    Id = 4,
                    Title = "مراجع محتوى",
                    Description = "مراجعة المحتوى أو رفض المحتوى",
                    Icon = "search-check",
                    IconBg = "text-amber-600 bg-amber-50 border-amber-200",
                    MembersCount = 25,
                    ViewPermission = "allow",
                    AddPermission = "partial",
                    EditPermission = "partial",
                    DeletePermission = "deny",
                    PublishPermission = "partial",
                    Status = "active"
                },
                new RolePermissionViewModel
                {
                    Id = 5,
                    Title = "موظف دعم",
                    Description = "عرض المصادر المسموح بها فقط",
                    Icon = "headphones",
                    IconBg = "text-teal-600 bg-teal-50 border-teal-200",
                    MembersCount = 40,
                    ViewPermission = "allow",
                    AddPermission = "partial",
                    EditPermission = "partial",
                    DeletePermission = "deny",
                    PublishPermission = "deny",
                    Status = "active"
                },
                new RolePermissionViewModel
                {
                    Id = 6,
                    Title = "موظف عادي",
                    Description = "عرض المصادر فقط",
                    Icon = "user",
                    IconBg = "text-slate-600 bg-slate-100 border-slate-200",
                    MembersCount = 18,
                    ViewPermission = "allow",
                    AddPermission = "deny",
                    EditPermission = "deny",
                    DeletePermission = "deny",
                    PublishPermission = "deny",
                    Status = "active"
                },
                new RolePermissionViewModel
                {
                    Id = 7,
                    Title = "متدرب",
                    Description = "وصول محدود للتدريب",
                    Icon = "graduation-cap",
                    IconBg = "text-indigo-600 bg-indigo-50 border-indigo-200",
                    MembersCount = 3,
                    ViewPermission = "deny",
                    AddPermission = "deny",
                    EditPermission = "deny",
                    DeletePermission = "deny",
                    PublishPermission = "deny",
                    Status = "inactive"
                }
            };
        }

        public static List<UnansweredQuestionViewModel> GetUnansweredQuestions()
        {
            return new List<UnansweredQuestionViewModel>
            {
                new UnansweredQuestionViewModel { Id = 1, Question = "هل يوجد شحن سريع خلال 24 ساعة إلى مدينة مصراتة ؟", Store = "لوكسيرا ليبيا", Country = "ليبيا", Flag = "🇱🇾", Category = "الشحن والتوصيل", Date = "اليوم", Time = "10:24 ص", Attempts = 3, Priority = "عالية", Status = "غير مجابة" },
                new UnansweredQuestionViewModel { Id = 2, Question = "هل يمكن استبدال المنتج بعد فتح العبوة ؟", Store = "لوكسيرا ليبيا", Country = "ليبيا", Flag = "🇱🇾", Category = "الاستبدال والاسترجاع", Date = "اليوم", Time = "09:47 ص", Attempts = 2, Priority = "متوسطة", Status = "غير مجابة" },
                new UnansweredQuestionViewModel { Id = 3, Question = "ما هي مدة الضمان على الشامبو الطبي للرجال ؟", Store = "لوكسيرا ليبيا", Country = "ليبيا", Flag = "🇱🇾", Category = "الضمان", Date = "أمس", Time = "06:15 م", Attempts = 1, Priority = "متوسطة", Status = "غير مجابة" },
                new UnansweredQuestionViewModel { Id = 4, Question = "هل منتجاتكم أصلية 100% ؟", Store = "لوكسيرا العراق", Country = "العراق", Flag = "🇮🇶", Category = "المنتجات", Date = "أمس", Time = "04:32 م", Attempts = 2, Priority = "متوسطة", Status = "غير مجابة" },
                new UnansweredQuestionViewModel { Id = 5, Question = "كم تكلفة الشحن إلى إسطنبول ؟", Store = "لوكسيرا تركيا", Country = "تركيا", Flag = "🇹🇷", Category = "الشحن والتوصيل", Date = "أمس", Time = "02:11 م", Attempts = 2, Priority = "متوسطة", Status = "غير مجابة" },
                new UnansweredQuestionViewModel { Id = 6, Question = "هل يوجد خصم عند شراء أكثر من قطعة ؟", Store = "لوكسيرا ليبيا", Country = "ليبيا", Flag = "🇱🇾", Category = "العروض والخصومات", Date = "أمس", Time = "11:08 ص", Attempts = 4, Priority = "عالية", Status = "غير مجابة" },
                new UnansweredQuestionViewModel { Id = 7, Question = "ما هي طرق الدفع المتاحة ؟", Store = "لوكسيرا ليبيا", Country = "ليبيا", Flag = "🇱🇾", Category = "طرق الدفع", Date = "2024-05-18", Time = "10:21 م", Attempts = 1, Priority = "منخفضة", Status = "غير مجابة" }
            };
        }

        public static List<AnsweredReviewViewModel> GetAnsweredReviews()
        {
            return new List<AnsweredReviewViewModel>
            {
                new AnsweredReviewViewModel { Id = "54872", Question = "كم مدة توصيل الطلبات إلى ليبيا؟", Store = "لوكسيرا ليبيا", Country = "ليبيا", Flag = "🇱🇾", EmployeeName = "بشير", EmployeeAvatar = "https://images.unsplash.com/photo-1534528741775-53994a69daeb?w=100&auto=format&fit=crop&q=80", Date = "27/05/2024", Time = "10:24 ص", Status = "تحتاج تعديل", StatusType = "warning", Rating = 3 },
                new AnsweredReviewViewModel { Id = "54871", Question = "هل يمكن الاستبدال بعد فتح المنتج؟", Store = "لوكسيرا ليبيا", Country = "ليبيا", Flag = "🇱🇾", EmployeeName = "أحمد", EmployeeAvatar = "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=100&auto=format&fit=crop&q=80", Date = "27/05/2024", Time = "09:47 ص", Status = "قيد المراجعة", StatusType = "pending", Rating = 4 },
                new AnsweredReviewViewModel { Id = "54870", Question = "ما هي طرق الدفع المتاحة؟", Store = "لوكسيرا ليبيا", Country = "ليبيا", Flag = "🇱🇾", EmployeeName = "أسماء", EmployeeAvatar = "https://images.unsplash.com/photo-1494790108377-be9c29b29330?w=100&auto=format&fit=crop&q=80", Date = "27/05/2024", Time = "09:12 ص", Status = "معتمدة", StatusType = "approved", Rating = 5 },
                new AnsweredReviewViewModel { Id = "54869", Question = "هل يوجد ضمان على المنتجات؟", Store = "لوكسيرا ليبيا", Country = "ليبيا", Flag = "🇱🇾", EmployeeName = "الطاهر", EmployeeAvatar = "https://images.unsplash.com/photo-1500648767791-00dcc994a43e?w=100&auto=format&fit=crop&q=80", Date = "26/05/2024", Time = "06:15 م", Status = "تحتاج تعديل", StatusType = "warning", Rating = 3 },
                new AnsweredReviewViewModel { Id = "54868", Question = "كم تكلفة الشحن داخل ليبيا؟", Store = "لوكسيرا ليبيا", Country = "ليبيا", Flag = "🇱🇾", EmployeeName = "محمد", EmployeeAvatar = "https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?w=100&auto=format&fit=crop&q=80", Date = "26/05/2024", Time = "04:32 م", Status = "معتمدة", StatusType = "approved", Rating = 5 },
                new AnsweredReviewViewModel { Id = "54867", Question = "ما هي سياسة الاسترجاع؟", Store = "لوكسيرا ليبيا", Country = "ليبيا", Flag = "🇱🇾", EmployeeName = "أسماء", EmployeeAvatar = "https://images.unsplash.com/photo-1544005313-94ddf0286df2?w=100&auto=format&fit=crop&q=80", Date = "26/05/2024", Time = "02:11 م", Status = "قيد المراجعة", StatusType = "pending", Rating = 4 },
                new AnsweredReviewViewModel { Id = "54866", Question = "هل يتوفر الدفع عند الاستلام؟", Store = "لوكسيرا ليبيا", Country = "ليبيا", Flag = "🇱🇾", EmployeeName = "أسماء", EmployeeAvatar = "https://images.unsplash.com/photo-1534528741775-53994a69daeb?w=100&auto=format&fit=crop&q=80", Date = "26/05/2024", Time = "11:08 ص", Status = "معتمدة", StatusType = "approved", Rating = 5 },
                new AnsweredReviewViewModel { Id = "54865", Question = "هل يمكن تعديل عنوان الطلب؟", Store = "لوكسيرا ليبيا", Country = "ليبيا", Flag = "🇱🇾", EmployeeName = "الطاهر", EmployeeAvatar = "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=100&auto=format&fit=crop&q=80", Date = "26/05/2024", Time = "10:21 ص", Status = "تحتاج تعديل", StatusType = "warning", Rating = 3 }
            };
        }

        public static (List<UsageStatViewModel> stats, List<UsageHistoryViewModel> history) GetUsageHistory()
        {
            var stats = new List<UsageStatViewModel>
            {
                new UsageStatViewModel { Title = "إجمالي المحادثات", Value = "2,458", Change = "+18.6%", Icon = "message-circle", IconWrapper = "bg-teal-50 text-[#00a896]" },
                new UsageStatViewModel { Title = "إجمالي الأسئلة", Value = "3,125", Change = "+14.3%", Icon = "help-circle", IconWrapper = "bg-sky-50 text-sky-500" },
                new UsageStatViewModel { Title = "متوسط الدقة", Value = "93.4%", Change = "+2.7%", Icon = "target", IconWrapper = "bg-emerald-50 text-emerald-500" },
                new UsageStatViewModel { Title = "متوسط وقت الاستجابة", Value = "3.6 ث", Change = "-0.8", Icon = "clock", IconWrapper = "bg-purple-50 text-purple-500" }
            };

            var history = new List<UsageHistoryViewModel>
            {
                new UsageHistoryViewModel { Id = 1, DateTime = "27/05/2024 10:24", EmployeeName = "محمد أحمد", EmployeeAvatar = "https://images.unsplash.com/photo-1534528741775-53994a69daeb?w=100&auto=format&fit=crop&q=80", Country = "ليبيا", Flag = "🇱🇾", Store = "لوكسيرا ليبيا", RequestType = "استفسار عام", RequestTypeStyle = "bg-sky-50 text-sky-600 border-sky-100", QuestionCount = "2.8", Accuracy = "95%", ResponseTime = "2.8", Rating = 5 },
                new UsageHistoryViewModel { Id = 2, DateTime = "27/05/2024 09:47", EmployeeName = "أحمد الشاعر", EmployeeAvatar = "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=100&auto=format&fit=crop&q=80", Country = "ليبيا", Flag = "🇱🇾", Store = "لوكسيرا ليبيا", RequestType = "تتبع طلب", RequestTypeStyle = "bg-emerald-50 text-emerald-600 border-emerald-100", QuestionCount = "3.1", Accuracy = "92%", ResponseTime = "3.1", Rating = 4 },
                new UsageHistoryViewModel { Id = 3, DateTime = "27/05/2024 09:12", EmployeeName = "أسماء علي", EmployeeAvatar = "https://images.unsplash.com/photo-1494790108377-be9c29b29330?w=100&auto=format&fit=crop&q=80", Country = "ليبيا", Flag = "🇱🇾", Store = "لوكسيرا ليبيا", RequestType = "سياسة استرجاع", RequestTypeStyle = "bg-amber-50 text-amber-600 border-amber-100", QuestionCount = "3.4", Accuracy = "94%", ResponseTime = "3.4", Rating = 5 },
                new UsageHistoryViewModel { Id = 4, DateTime = "27/05/2024 08:55", EmployeeName = "سارة محمد", EmployeeAvatar = "https://images.unsplash.com/photo-1544005313-94ddf0286df2?w=100&auto=format&fit=crop&q=80", Country = "ليبيا", Flag = "🇱🇾", Store = "لوكسيرا ليبيا", RequestType = "مقاسات المنتج", RequestTypeStyle = "bg-purple-50 text-purple-600 border-purple-100", QuestionCount = "2.6", Accuracy = "90%", ResponseTime = "2.6", Rating = 4 },
                new UsageHistoryViewModel { Id = 5, DateTime = "26/05/2024 11:08", EmployeeName = "خالد منصور", EmployeeAvatar = "https://images.unsplash.com/photo-1500648767791-00dcc994a43e?w=100&auto=format&fit=crop&q=80", Country = "العراق", Flag = "🇮🇶", Store = "لوكسيرا العراق", RequestType = "سعر وتوصيل", RequestTypeStyle = "bg-teal-50 text-teal-600 border-teal-100", QuestionCount = "4.0", Accuracy = "96%", ResponseTime = "4.0", Rating = 5 },
                new UsageHistoryViewModel { Id = 6, DateTime = "26/05/2024 10:21", EmployeeName = "نورا حسين", EmployeeAvatar = "https://images.unsplash.com/photo-1534528741775-53994a69daeb?w=100&auto=format&fit=crop&q=80", Country = "ليبيا", Flag = "🇱🇾", Store = "لوكسيرا ليبيا", RequestType = "عرض وخصومات", RequestTypeStyle = "bg-rose-50 text-rose-500 border-rose-100", QuestionCount = "2.2", Accuracy = "91%", ResponseTime = "2.2", Rating = 4 },
                new UsageHistoryViewModel { Id = 7, DateTime = "26/05/2024 09:30", EmployeeName = "وليد علي", EmployeeAvatar = "https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?w=100&auto=format&fit=crop&q=80", Country = "تركيا", Flag = "🇹🇷", Store = "لوكسيرا تركيا", RequestType = "استفسار عام", RequestTypeStyle = "bg-sky-50 text-sky-600 border-sky-100", QuestionCount = "3.8", Accuracy = "93%", ResponseTime = "3.8", Rating = 5 },
                new UsageHistoryViewModel { Id = 8, DateTime = "26/05/2024 08:17", EmployeeName = "مريم خالد", EmployeeAvatar = "https://images.unsplash.com/photo-1544005313-94ddf0286df2?w=100&auto=format&fit=crop&q=80", Country = "ليبيا", Flag = "🇱🇾", Store = "لوكسيرا ليبيا", RequestType = "تتبع طلب", RequestTypeStyle = "bg-emerald-50 text-emerald-600 border-emerald-100", QuestionCount = "2.1", Accuracy = "95%", ResponseTime = "2.1", Rating = 5 }
            };

            return (stats, history);
        }
    }
}
