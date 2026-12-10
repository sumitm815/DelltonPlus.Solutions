namespace DelltonPlus.Solutions.Website.Content;

/// <summary>
/// Company details and product catalogue shown on the public website.
/// Every statement here must describe something that exists today. Update this file when a product changes.
/// </summary>
public static class Company
{
    public const string Name = "DelltonPlus Solutions";
    public const string LegalName = "DelltonPlus Solutions Private Limited";
    public const string Email = "contact@delltonplus.com";
    public const string Phone = "+91 98107 92293";
    public const string PhoneLink = "tel:+919810792293";
    public const string AddressLine1 = "Sunrise Campus, First Floor";
    public const string AddressLine2 = "Ambah Bypass Road, Morena";
    public const string AddressLine3 = "Madhya Pradesh 476001, India";
    public const string Hours = "Monday to Friday, 9:00 AM to 6:00 PM IST";
    public const string Founded = "October 2024";
    public const string MapLink = "https://www.google.com/maps/search/?api=1&query=Ambah+Bypass+Road+Morena+Madhya+Pradesh+476001";
}

public record Feature(string Icon, string Title, string Text);

public record Question(string Ask, string Answer);

public record Product
{
    public required string Slug { get; init; }
    public required string Name { get; init; }
    public required string ShortName { get; init; }
    public required string Category { get; init; }
    public required string Icon { get; init; }
    /// <summary>CSS modifier that selects the product accent colour (see .accent-* in site.css).</summary>
    public required string Accent { get; init; }
    public required string Headline { get; init; }
    public required string Summary { get; init; }
    public required string Audience { get; init; }
    public required string[] Highlights { get; init; }
    public required Feature[] Modules { get; init; }
    public required string[] Workflow { get; init; }
    public required Question[] Questions { get; init; }
    /// <summary>False for solutions that are delivered as a scoped project rather than a ready product.</summary>
    public bool IsReadyProduct { get; init; } = true;
    public string? LiveUrl { get; init; }
    public string? Note { get; init; }

    public string Url => $"/products/{Slug}";
    /// <summary>The product's own Dellton+ app icon (wwwroot/images/products/{slug}.svg).</summary>
    public string IconImage => $"images/products/{Slug}.svg";
    public string EnquiryUrl => $"/contact?product={Slug}";
    public string CallToAction => IsReadyProduct ? "Book a demo" : "Discuss your requirements";
}

public static class ProductCatalog
{
    public static readonly Product[] All =
    [
        new()
        {
            Slug = "hrms",
            Name = "DelltonPlus HRMS",
            ShortName = "HRMS",
            Category = "Human Resources & Payroll",
            Icon = "badge",
            Accent = "violet",
            Headline = "Run your people operations from hiring to payroll",
            Summary = "A human resource management system covering recruitment, onboarding, attendance, leave, payroll, performance and employee self-service, with approvals built into the daily work.",
            Audience = "Companies with several branches, departments or shifts that want one record for every employee.",
            Highlights = ["Hiring, joining and employee records", "Attendance by web, phone or kiosk", "Leave and payroll with approvals", "Employee app for daily self-service"],
            Modules =
            [
                new("account_tree", "Organization & access", "Legal entities, business units, branches, departments, grades and positions, with each HR user limited to the data inside their access scope."),
                new("person_search", "Recruitment & careers", "Job requisitions, a careers site, candidate consent, interview scorecards, a pipeline board and offers with approval."),
                new("how_to_reg", "Onboarding", "Joining checklists, a secure joiner portal for details and documents, HR verification and employee activation."),
                new("folder_shared", "Employee records", "Employee master, transfers and promotions with effective dates, letters, document review, expiry tracking and typed-name signing."),
                new("fingerprint", "Attendance & shifts", "Rosters, shift swaps and overtime, web punch, geo-fenced phone punch, shared QR or PIN kiosk and import of biometric logs."),
                new("event_available", "Leave", "Leave types, holidays, versioned policies, a leave ledger, accrual, year close, encashment and a team calendar."),
                new("payments", "Payroll", "Salary structures, statutory rules you verify before publishing, pay runs with approval, payslips, loans and bank files."),
                new("trending_up", "Performance & learning", "Goals, review cycles, feedback, calibration, courses, quizzes, certificates and skill gaps."),
                new("support_agent", "Help desk, assets & exit", "Employee case handling, asset issue and return, resignation, clearance and settlement preparation."),
                new("receipt_long", "Travel, expense & engagement", "Travel requests, expense claims with receipts, surveys, recognition and a grievance channel."),
                new("fact_check", "Approvals & compliance", "Multi-step approval flows, delegation and reminders, a compliance calendar, policy acknowledgements and audit trail."),
                new("bar_chart", "Reports", "Workforce, hiring, leave and attendance reports with charts, CSV and PDF export and a report builder.")
            ],
            Workflow = ["Set up your organization, policies and shifts", "Hire and onboard through guided steps", "Capture attendance and approve leave", "Lock the month and run payroll"],
            Questions =
            [
                new("Can employees use it on their phones?", "There is a DelltonPlus employee app for attendance, leave, approvals and self-service. We confirm the supported devices for your team during the demo."),
                new("Can it connect directly to our biometric machine?", "Attendance logs exported from a biometric terminal can be uploaded through our Windows utility. A direct live device connection is not available today."),
                new("Does it handle statutory payroll rules?", "You define and publish statutory rules after your accountant or consultant verifies them. We walk through your payroll structure before go-live.")
            ]
        },
        new()
        {
            Slug = "accounting",
            Name = "DelltonPlus Accounting",
            ShortName = "Accounting",
            Category = "Accounting, Billing & Inventory",
            Icon = "account_balance",
            Accent = "emerald",
            Headline = "Billing, stock and accounts that stay connected",
            Summary = "Manage sales, purchases, inventory, receipts, payments and books of account in one workflow, so outstanding balances and stock reflect the documents your team posts.",
            Audience = "Traders, wholesalers, retailers and service businesses in India.",
            Highlights = ["Quotation to invoice to receipt", "Warehouse, batch and serial stock", "Counter billing (POS)", "Ledgers, P&L and balance sheet"],
            Modules =
            [
                new("receipt_long", "Sales", "Quotations, orders, dispatches, invoices, credit notes and debit notes."),
                new("shopping_cart", "Purchase", "Requests for quotation, orders, goods receipts, purchase invoices and vendor notes."),
                new("inventory_2", "Inventory", "Products, brands, attributes, warehouses, batch and serial numbers and stock movements."),
                new("point_of_sale", "Point of sale", "Counter billing, counters and sessions, split payments and end-of-shift summary."),
                new("payments", "Receipts & payments", "Record money in and out and allocate it against specific bills, including part payments."),
                new("menu_book", "Books of account", "Vouchers, ledgers, trial balance, profit and loss, balance sheet and financial year close."),
                new("gavel", "GST support", "GST registrations, GST reports, return filing status tracking and GSTR-2B matching."),
                new("account_balance", "Bank reconciliation", "Import bank statements, map columns and reconcile transactions."),
                new("move_down", "Assisted migration", "Bring data from Tally, or from Excel and CSV exports of other software, with mapping and review."),
                new("tune", "Industry setup", "Guided setup with industry templates for masters and accounting structure."),
                new("insights", "Owner reports", "Receivables, payables, sales, stock and expense views for day-to-day decisions.")
            ],
            Workflow = ["Choose an industry template and add masters", "Import opening balances and review them", "Bill, purchase and collect every day", "Reconcile and review your reports"],
            Questions =
            [
                new("Does it file GST returns directly with the government portal?", "No. It provides GST reports, GSTR-2B matching and filing status tracking. Returns are filed by you or your accountant on the portal."),
                new("Can we move from our existing software?", "Yes, with an assisted migration for Tally and for supported Excel or CSV exports. We review your data first and agree what will be moved."),
                new("Can we try it with our own items and bills?", "Yes. Share a few sample items and a sample bill and we will show your workflow in the demo.")
            ],
            LiveUrl = "https://accounting.delltonplus.com"
        },
        new()
        {
            Slug = "marketing",
            Name = "DelltonPlus Marketing",
            ShortName = "Marketing",
            Category = "Marketing & Lead Management",
            Icon = "campaign",
            Accent = "rose",
            Headline = "Plan content, publish it and follow up every lead",
            Summary = "Keep brand knowledge, content approvals, social publishing, campaigns and leads in one place, with AI assistance that drafts from your own brand information.",
            Audience = "Businesses and marketing teams that manage their own social channels and enquiries.",
            Highlights = ["Brand voice and audience profiles", "AI-assisted drafts with approval", "Scheduled social publishing", "Lead pipeline with follow-ups"],
            Modules =
            [
                new("psychology", "Brand knowledge", "Brand voice, vocabulary, messaging pillars, audience personas, competitor notes and response templates."),
                new("flag", "Strategy", "Strategy plans, goals and review notes."),
                new("edit_note", "Content workspace", "Ideas, briefs, drafts, versions, channel variants, media library and an editorial calendar."),
                new("auto_awesome", "AI assistance", "Draft and rewrite content using your business context, with generation history and usage records."),
                new("task_alt", "Approvals & scheduling", "Approval steps before publishing, a publishing queue and logs of failed attempts."),
                new("share", "Meta channels", "Connect your Meta business accounts to publish to channels such as Facebook and Instagram and receive lead events."),
                new("track_changes", "Campaigns", "Objectives, budgets, audiences, creatives, milestones and performance snapshots."),
                new("filter_alt", "Leads", "Sources, stages, scoring rules, assignment, notes, follow-ups and conversion history."),
                new("insights", "Reports & automation", "Dashboards, notification templates and rule-based suggestions.")
            ],
            Workflow = ["Describe your business and brand", "Create and approve content", "Schedule and publish", "Capture and follow up leads"],
            Questions =
            [
                new("Does AI publish content on its own?", "AI helps you draft. Your team reviews the content and your approval rules decide what gets published."),
                new("Which social channels can we connect?", "Publishing works through Meta business integrations. Channel availability depends on your account type and the permissions Meta grants, which we check during setup."),
                new("Are AI costs included?", "AI generation uses a third-party provider. Usage limits and charges are confirmed in your quotation.")
            ]
        },
        new()
        {
            Slug = "oneplatform",
            Name = "OnePlatform Education ERP",
            ShortName = "OnePlatform",
            Category = "Schools, Colleges & Institutes",
            Icon = "school",
            Accent = "blue",
            Headline = "One system for admissions, academics and administration",
            Summary = "A multi-institution ERP for schools and colleges that brings admissions, students, attendance, fees, examinations, staff, library, transport and the institution website together.",
            Audience = "Schools, colleges and coaching institutes, including groups with several branches.",
            Highlights = ["Online admission applications", "Fees, defaulters and receipts", "Exams, grades and report cards", "Role-based dashboards"],
            Modules =
            [
                new("app_registration", "Admissions", "Online application form, enquiry handling and admission workflow with documents."),
                new("groups", "Student management", "Student and parent records, promotions and certificates."),
                new("event_available", "Attendance & leave", "Student attendance, staff attendance, leave management and reports."),
                new("payments", "Fees", "Fee heads, fee structures, transactions, discounts and defaulter lists."),
                new("auto_stories", "Academics", "Courses, subjects, chapters, syllabus tracking, lesson plans and teacher assignments."),
                new("assignment", "Examinations", "Exam schedules, marks, grading policies, results and report cards."),
                new("quiz", "Online examination", "Question bank, paper patterns, paper generation, exam monitoring and result analysis."),
                new("badge", "HR & payroll", "Employee records, leave, payroll, performance and exit handling."),
                new("local_library", "Library", "Books, members, issue and return, fines and vendors."),
                new("directions_bus", "Transport", "Routes, vehicles, staff, assignments and maintenance."),
                new("web", "Website & communication", "News, events, gallery, blog, announcements, messages and enquiry follow-up."),
                new("admin_panel_settings", "Roles & setup", "Setup wizard, branch selection, user roles, menus and dashboards for each role.")
            ],
            Workflow = ["Set up branches, sessions and classes", "Open admissions", "Manage teaching, attendance and fees", "Conduct exams and publish results"],
            Questions =
            [
                new("Can we start with only some modules?", "Yes. We agree the modules for your institution first and add others when your team is ready."),
                new("Will our staff get training?", "Training for the agreed users is part of the onboarding plan we set out in the quotation.")
            ]
        },
        new()
        {
            Slug = "real-estate",
            Name = "Real Estate Solution",
            ShortName = "Real Estate",
            Category = "Property & Sales Management",
            Icon = "apartment",
            Accent = "amber",
            Headline = "A property website and sales system built around your process",
            Summary = "A web solution for real estate businesses covering property listings, enquiries, site visits, customer relationships and verification. We build it to the scope we agree with you.",
            Audience = "Real estate developers, brokers and property sales teams.",
            Highlights = ["Public property website", "Enquiry to site visit follow-up", "Buyer and seller verification", "Delivered to an agreed scope"],
            Modules =
            [
                new("manage_accounts", "Users & roles", "Registration and access for buyers, sellers, sales people, employees and administrators."),
                new("home_work", "Property management", "Property details, images, documents, review before publishing and availability status."),
                new("filter_alt", "Leads & site visits", "Enquiry capture, qualification, assignment, visit planning, outcomes and follow-ups."),
                new("mail", "CRM & offers", "Newsletters, email and message templates and offers for customers."),
                new("search", "Search & suggestions", "Property search and filters, with AI-assisted interest suggestions where it is part of the scope."),
                new("verified_user", "KYC", "Collection and review of buyer and seller verification documents."),
                new("notifications", "Notifications & reports", "Alerts for your team and customers, with activity and sales reports.")
            ],
            Workflow = ["Discuss your process and users", "Approve the scope document", "Review the build in stages", "Launch and train your team"],
            Questions =
            [
                new("Is this a ready-made product?", "No. It is delivered as a project. The modules shown here form our starting scope, and the final features are written into your statement of work."),
                new("How are changes handled?", "Features added after the scope is approved are handled through a documented change request.")
            ],
            IsReadyProduct = false,
            Note = "Delivered as a scoped project"
        }
    ];

    public static Product? Find(string? slug) =>
        All.FirstOrDefault(p => string.Equals(p.Slug, slug, StringComparison.OrdinalIgnoreCase));
}

public record Service(string Id, string Icon, string Accent, string Title, string Short, string Text, Feature[] Items);

/// <summary>IT services offered by the company. Keep the ids stable: they are used as page anchors and enquiry values.</summary>
public static class ServiceCatalog
{
    public static readonly Service[] All =
    [
        new("ai", "auto_awesome", "violet", "AI-assisted features", "Drafting, document reading and suggestions",
            "Use AI where it saves time, and keep a person responsible for the result.",
        [
            new("edit_note", "Content drafting", "Drafts based on your business information, reviewed before use."),
            new("document_scanner", "Document reading", "Extract data from documents for review and import."),
            new("lightbulb", "Suggestions", "Recommendations that help staff decide the next step."),
            new("monitoring", "Usage control", "Records of AI use so that cost stays visible.")
        ]),
        new("cloud", "cloud_upload", "blue", "Cloud deployment & support", "Hosting setup, training and ongoing care",
            "Put your application online properly and keep it looked after.",
        [
            new("dns", "Hosting setup", "Server or cloud deployment, domain and secure connection."),
            new("database", "Database care", "Backup planning and update scripts."),
            new("school", "Training", "Role-wise sessions and written user guides."),
            new("support_agent", "Ongoing support", "Fixes and improvements on terms agreed in writing.")
        ]),
        new("software", "code", "emerald", "Custom software development", "Web, mobile and desktop applications",
            "Applications designed around your users and rules, built in stages so you can review progress.",
        [
            new("web", "Web applications", "Admin systems, customer portals and public websites."),
            new("smartphone", "Mobile apps", "Employee and business apps built with .NET MAUI."),
            new("desktop_windows", "Windows utilities", "Desktop tools for terminals, data upload and migration."),
            new("api", "APIs & databases", "Back-end services and SQL Server database design.")
        ]),
        new("integration", "hub", "amber", "Integrations & data migration", "Connect services and move old data",
            "Make your systems work together and bring old data across with checks.",
        [
            new("credit_card", "Payment gateways", "Online collection through a payment provider you choose and are approved for."),
            new("share", "Social & messaging", "Meta business integrations for publishing and lead capture."),
            new("key", "Single sign-in", "One login with roles and permissions across applications."),
            new("move_down", "Data migration", "Mapping, import, validation and reconciliation of existing records.")
        ])
    ];

    public static readonly string[] Technologies =
    [
        "C# / .NET", "ASP.NET Core", "Blazor", ".NET MAUI", "SQL Server", "Entity Framework Core", "REST APIs", "OpenAI API", "Meta APIs"
    ];
}
