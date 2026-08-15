# LUXIRA Employee Assistant - ASP.NET Core 8.0 MVC

A modern, responsive Arabic RTL Employee Assistant and Knowledge Management dashboard migrated to **ASP.NET Core 8.0 MVC with Razor Views** and **Tailwind CSS**.

## Project Architecture

```text
luxira-employee-assistant/
│
├── Controllers/
│   └── HomeController.cs                 # All page routes & navigation
│
├── Models/
│   ├── ViewModels/
│   │   └── ViewModels.cs                 # Strongly typed models
│   └── Data/
│       └── MockDataRepository.cs         # In-memory datasets
│
├── Views/
│   ├── _ViewImports.cshtml
│   ├── _ViewStart.cshtml
│   ├── Shared/
│   │   ├── _Layout.cshtml                # RTL layout with Cairo typography
│   │   ├── _Header.cshtml                # App header with notification badge
│   │   ├── _SidebarDrawer.cshtml         # Slide-over navigation drawer
│   │   ├── _KnowledgeModal.cshtml        # Rich modal for adding knowledge items
│   │   └── _PermissionIndicator.cshtml   # Permission status badges
│   └── Home/
│       ├── Index.cshtml                  # مساعد الموظف (Live Chat)
│       ├── KnowledgeBase.cshtml          # قاعدة المعرفة (Knowledge Base)
│       ├── Unanswered.cshtml             # الأسئلة غير المجابة (Unanswered Questions)
│       ├── ReviewAnswers.cshtml          # مراجعة الأجوبة (Review Answers)
│       ├── AiHistory.cshtml              # سجل استخدام AI (Usage History)
│       ├── Sources.cshtml                # إدارة المصادر (Knowledge Sources)
│       └── Permissions.cshtml            # صلاحيات المعرفة (Roles & Permissions)
│
├── wwwroot/
│   ├── css/
│   │   └── site.css                      # Standalone Tailwind CSS stylesheet
│   ├── js/
│   │   ├── site.js                       # Sidebar drawer, ESC handlers, icon init
│   │   ├── chat.js                       # Chat messaging & auto-scroll
│   │   └── knowledge-modal.js            # Modal controls & table search
│   ├── images/                           # Brand assets, logos & avatars
│   ├── lib/
│   │   └── lucide.min.js                 # Standalone Lucide icons library
│   └── favicon.svg
│
├── Program.cs                            # Application startup configuration
├── appsettings.json
└── LuxiraEmployeeAssistant.csproj        # .NET 8.0 Web project file
```

## Running Locally

To run the application:

```bash
dotnet run
```

Navigate to `http://localhost:5000` (or the port specified in terminal output).
