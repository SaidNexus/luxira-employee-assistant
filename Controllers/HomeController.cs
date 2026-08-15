using Microsoft.AspNetCore.Mvc;
using LuxiraEmployeeAssistant.Models.Data;
using LuxiraEmployeeAssistant.Models.ViewModels;

namespace LuxiraEmployeeAssistant.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        [Route("")]
        [Route("Home")]
        [Route("Home/Index")]
        public IActionResult Index()
        {
            ViewData["CurrentPath"] = "/";
            ViewData["Title"] = "مساعد الموظف";
            ViewData["Subtitle"] = "";
            ViewData["IconName"] = "bot";
            var messages = MockDataRepository.GetInitialMessages();
            return View(messages);
        }

        [HttpGet]
        [Route("knowledge-base")]
        public IActionResult KnowledgeBase()
        {
            ViewData["CurrentPath"] = "/knowledge-base";
            ViewData["Title"] = "قاعدة المعرفة";
            ViewData["Subtitle"] = "";
            ViewData["IconName"] = "book-open";
            var knowledge = MockDataRepository.GetKnowledgeData();
            return View(knowledge);
        }

        [HttpGet]
        [Route("unanswered")]
        public IActionResult Unanswered()
        {
            ViewData["CurrentPath"] = "/unanswered";
            ViewData["Title"] = "الأسئلة غير المجابة";
            ViewData["Subtitle"] = "";
            ViewData["IconName"] = "help-circle";
            var questions = MockDataRepository.GetUnansweredQuestions();
            return View(questions);
        }

        [HttpGet]
        [Route("review-answers")]
        public IActionResult ReviewAnswers()
        {
            ViewData["CurrentPath"] = "/review-answers";
            ViewData["Title"] = "مراجعة الأجوبة ";
            ViewData["Subtitle"] = "مراجة وتقييم اجابات مساعد الموظف";
            ViewData["IconName"] = "check-circle-2";
            var reviews = MockDataRepository.GetAnsweredReviews();
            return View(reviews);
        }

        [HttpGet]
        [Route("ai-history")]
        public IActionResult AiHistory()
        {
            ViewData["CurrentPath"] = "/ai-history";
            ViewData["Title"] = "سجل استخدام AI";
            ViewData["Subtitle"] = "ستعراض وتحليل جميع استخدامات مساعد الذكاء الاصطناعي";
            ViewData["IconName"] = "history";
            var (stats, history) = MockDataRepository.GetUsageHistory();
            ViewBag.Stats = stats;
            return View(history);
        }

        [HttpGet]
        [Route("sources")]
        public IActionResult Sources()
        {
            ViewData["CurrentPath"] = "/sources";
            ViewData["Title"] = "إدارة المصادر";
            ViewData["Subtitle"] = "اداة وتنظيم جميع مصادر المعرفة المستخدمة في AI";
            ViewData["IconName"] = "folder-git-2";
            var (stats, sources) = MockDataRepository.GetKnowledgeSources();
            ViewBag.Stats = stats;
            return View(sources);
        }

        [HttpGet]
        [Route("permissions")]
        public IActionResult Permissions()
        {
            ViewData["CurrentPath"] = "/permissions";
            ViewData["Title"] = "ادارة صلاحيات المعرفة";
            ViewData["Subtitle"] = "ادارة الصلاحيات والوصول الي مصادر المعرفة والحتوي";
            ViewData["IconName"] = "shield-check";
            var roles = MockDataRepository.GetRolesPermissions();
            return View(roles);
        }

        [HttpGet]
        [Route("statistics")]
        public IActionResult Statistics()
        {
            ViewData["CurrentPath"] = "/statistics";
            ViewData["Title"] = "إحصائيات الأسئلة";
            ViewData["Subtitle"] = "";
            ViewData["IconName"] = "bar-chart-3";
            return RedirectToAction(nameof(Unanswered));
        }

        [HttpGet]
        [Route("notifications")]
        public IActionResult Notifications()
        {
            ViewData["CurrentPath"] = "/notifications";
            ViewData["Title"] = "تنبيهات المعلومات";
            ViewData["Subtitle"] = "";
            ViewData["IconName"] = "bell-ring";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Route("changelog")]
        public IActionResult Changelog()
        {
            ViewData["CurrentPath"] = "/changelog";
            ViewData["Title"] = "نسخ و تاريخ التعديلات ";
            ViewData["Subtitle"] = "";
            ViewData["IconName"] = "git-commit";
            return RedirectToAction(nameof(Permissions));
        }

        [HttpGet]
        [Route("settings")]
        public IActionResult Settings()
        {
            ViewData["CurrentPath"] = "/settings";
            ViewData["Title"] = "الإعدادات";
            ViewData["Subtitle"] = "";
            ViewData["IconName"] = "settings";
            return RedirectToAction(nameof(Index));
        }
    }
}
