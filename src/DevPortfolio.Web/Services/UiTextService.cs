using System.Globalization;

namespace DevPortfolio.Web.Services;

public class UiTextService : IUiTextService
{
    private static readonly Dictionary<string, (string En, string Th)> Strings = new(StringComparer.Ordinal)
    {
        // Navigation & Chrome
        ["Nav.SkipToMain"] = ("Skip to main content", "ข้ามไปยังเนื้อหาหลัก"),
        ["Nav.Home"] = ("Home", "หน้าแรก"),
        ["Nav.Projects"] = ("Projects", "ผลงาน"),
        ["Nav.Experience"] = ("Experience", "ประสบการณ์"),
        ["Nav.About"] = ("About", "เกี่ยวกับ"),
        ["Nav.Contact"] = ("Contact", "ติดต่อ"),
        ["Nav.ToggleMenu"] = ("Toggle navigation menu", "เปิด/ปิดเมนูนำทาง"),
        ["Nav.SwitchLanguage"] = ("Switch language", "สลับภาษา"),
        ["Footer.BuiltWith"] = ("Built with C#, ASP.NET Core MVC, EF Core & SQL Server.", "พัฒนาด้วย C#, ASP.NET Core MVC, EF Core และ SQL Server"),

        // Home Page
        ["Home.MetaDescription"] = (
            "Portfolio of a C# and ASP.NET Core developer building maintainable web applications with EF Core and Microsoft SQL Server.",
            "พอร์ตโฟลิโอนักพัฒนา C# และ ASP.NET Core เน้นการออกแบบเว็บแอปพลิเคชันที่ดูแลรักษาง่ายด้วย EF Core และ Microsoft SQL Server"),
        ["Home.HeroTitle"] = (
            "Building structured, maintainable web applications with .NET.",
            "พัฒนาเว็บแอปพลิเคชันด้วย C# และ .NET อย่างเป็นระบบและดูแลรักษาง่าย"),
        ["Home.HeroLead"] = (
            "Software developer focused on C#, ASP.NET Core, Entity Framework Core, and relational database design. I enjoy turning real operational requirements into clean, testable server-side applications.",
            "นักพัฒนาซอฟต์แวร์สาย C#, ASP.NET Core, Entity Framework Core และการออกแบบฐานข้อมูลเชิงสัมพันธ์ มุ่งเน้นการเปลี่ยนโจทย์การทำงานจริงให้เป็นระบบที่สะอาด ปลอดภัย และทดสอบได้"),
        ["Home.ViewProjects"] = ("View Projects", "ดูผลงานทั้งหมด"),
        ["Home.GetInTouch"] = ("Get in Touch", "ติดต่อพูดคุย"),
        ["Home.CoreFocus"] = ("Core Focus", "ความเชี่ยวชาญหลัก"),
        ["Home.PrimaryStack"] = ("Primary Stack", "เทคโนโลยีหลัก"),
        ["Home.DataAccess"] = ("Data Access", "จัดการข้อมูล"),
        ["Home.UiLayer"] = ("UI Layer", "ส่วนแสดงผล"),
        ["Home.Quality"] = ("Quality", "คุณภาพโค้ด"),
        ["Home.TechEyebrow"] = ("Technology Stack", "เทคโนโลยีที่ใช้"),
        ["Home.TechHeading"] = ("Primary Technologies", "เทคโนโลยีหลัก"),
        ["Home.SelectedWork"] = ("Selected Work", "ผลงานเด่น"),
        ["Home.FeaturedProjects"] = ("Featured Projects", "โปรเจกต์แนะนำ"),
        ["Home.AllProjects"] = ("All projects", "ดูโปรเจกต์ทั้งหมด"),
        ["Home.NoProjectsTitle"] = ("Published case studies will appear here.", "กรณีศึกษาโปรเจกต์ที่เผยแพร่แล้วจะแสดงที่นี่"),
        ["Home.NoProjectsBody"] = ("Projects are loaded directly from SQL Server once published through the portfolio catalog.", "ข้อมูลโปรเจกต์ดึงโดยตรงจาก SQL Server เมื่อเผยแพร่ผ่านระบบจัดการหลังบ้าน"),
        ["Home.BackgroundEyebrow"] = ("Background", "เส้นทางการทำงาน"),
        ["Home.ExperienceHeading"] = ("Experience Summary", "สรุปประสบการณ์ทำงาน"),
        ["Home.FullTimeline"] = ("Full timeline", "ดูประวัติทั้งหมด"),
        ["Home.NoExpTitle"] = ("Experience entries are managed in SQL Server.", "ข้อมูลประสบการณ์ทำงานจัดการผ่าน SQL Server"),
        ["Home.NoExpBody"] = ("Add verified roles and responsibilities to display the work history timeline here.", "สามารถเพิ่มประวัติการทำงานและหน้าที่รับผิดชอบผ่านหน้า Admin เพื่อแสดงผลที่นี่"),
        ["Home.CtaHeading"] = ("Interested in working together?", "สนใจร่วมงานหรือสอบถามข้อมูลเพิ่มเติม?"),
        ["Home.CtaBody"] = ("Open to C# / ASP.NET Core developer opportunities and technical discussions.", "เปิดรับโอกาสในตำแหน่ง C# / ASP.NET Core Developer และยินดีแลกเปลี่ยนด้านเทคนิค"),
        ["Home.SendMessage"] = ("Send a Message", "ส่งข้อความติดต่อ"),

        // Project Card & Listing
        ["Project.Featured"] = ("Featured", "แนะนำ"),
        ["Project.ReadCaseStudy"] = ("Read case study", "อ่านรายละเอียดโปรเจกต์"),
        ["Project.LiveDemo"] = ("Live Demo", "ดูตัวอย่างเว็บ"),
        ["Projects.Eyebrow"] = ("Portfolio", "พอร์ตโฟลิโอ"),
        ["Projects.Heading"] = ("Projects", "ผลงานโปรเจกต์"),
        ["Projects.Subtitle"] = ("Published software projects and engineering case studies loaded from Microsoft SQL Server.", "รวมผลงานพัฒนาซอฟต์แวร์และกรณีศึกษาที่เผยแพร่แล้ว ดึงข้อมูลจาก Microsoft SQL Server"),
        ["Projects.SearchLabel"] = ("Search", "ค้นหา"),
        ["Projects.SearchPlaceholder"] = ("Search by title, summary, or technology...", "ค้นหาจากชื่อโปรเจกต์ สรุป หรือเทคโนโลยี..."),
        ["Projects.TechLabel"] = ("Technology", "เทคโนโลยี"),
        ["Projects.AllTechnologies"] = ("All technologies", "ทุกเทคโนโลยี"),
        ["Projects.FilterButton"] = ("Filter", "กรองข้อมูล"),
        ["Projects.QuickFilter"] = ("Quick filter:", "ตัวกรองด่วน:"),
        ["Projects.All"] = ("All", "ทั้งหมด"),
        ["Projects.ResetFilters"] = ("Reset filters", "ล้างตัวกรอง"),
        ["Projects.Showing"] = ("Showing", "แสดง"),
        ["Projects.UnitSingular"] = ("project", "โปรเจกต์"),
        ["Projects.UnitPlural"] = ("projects", "โปรเจกต์"),
        ["Projects.NoMatchTitle"] = ("No matching projects found", "ไม่พบโปรเจกต์ที่ตรงกับเงื่อนไข"),
        ["Projects.NoMatchFiltered"] = ("No published projects matched your current search or technology filter.", "ไม่มีโปรเจกต์ที่เผยแพร่แล้วตรงกับคำค้นหาหรือเทคโนโลยีที่เลือก"),
        ["Projects.NoMatchEmpty"] = ("Published project case studies will appear here once added to the database.", "กรณีศึกษาโปรเจกต์จะแสดงที่นี่เมื่อเพิ่มและเผยแพร่ในฐานข้อมูล"),
        ["Projects.ClearFilters"] = ("Clear all filters", "ล้างตัวกรองทั้งหมด"),

        // Project Details
        ["Detail.BackToProjects"] = ("Back to Projects", "กลับไปหน้ารวมผลงาน"),
        ["Detail.CaseStudy"] = ("Case Study", "กรณีศึกษา"),
        ["Detail.ViewGitHub"] = ("View GitHub Repository", "ดูซอร์สโค้ดบน GitHub"),
        ["Detail.OpenDemo"] = ("Open Live Demo", "เปิดดูตัวอย่างจริง"),
        ["Detail.TechStack"] = ("Technology Stack", "เทคโนโลยีที่ใช้"),
        ["Detail.NoTech"] = ("No technologies assigned.", "ยังไม่ได้ระบุเทคโนโลยี"),
        ["Detail.Overview"] = ("Overview", "ภาพรวมโปรเจกต์"),
        ["Detail.Problem"] = ("Problem Statement", "ปัญหาและโจทย์ตั้งต้น"),
        ["Detail.Solution"] = ("Proposed Solution", "แนวทางการแก้ไข"),
        ["Detail.Responsibilities"] = ("My Responsibilities", "หน้าที่และความรับผิดชอบ"),
        ["Detail.Architecture"] = ("Technical Architecture", "สถาปัตยกรรมระบบ"),
        ["Detail.Database"] = ("Database Design", "การออกแบบฐานข้อมูล"),
        ["Detail.Challenges"] = ("Key Challenges & Lessons Learned", "ความท้าทายและบทเรียนที่ได้"),
        ["Detail.Screenshots"] = ("Screenshots", "ภาพหน้าจอระบบ"),
        ["Detail.NextSteps"] = ("Next Steps", "พูดคุยเพิ่มเติม"),
        ["Detail.QuestionsTitle"] = ("Questions about this project?", "มีคำถามเกี่ยวกับโปรเจกต์นี้หรือไม่?"),
        ["Detail.QuestionsBody"] = ("I am happy to walk through the architecture, schema decisions, or implementation details.", "ยินดีอธิบายรายละเอียดสถาปัตยกรรม การออกแบบฐานข้อมูล และแนวทางการพัฒนาเพิ่มเติมครับ"),
        ["Detail.DiscussProject"] = ("Discuss this Project", "สอบถามเกี่ยวกับโปรเจกต์นี้"),

        // About Page
        ["About.Eyebrow"] = ("About", "เกี่ยวกับผม"),
        ["About.Heading"] = ("C# / ASP.NET Core Developer", "นักพัฒนา C# / ASP.NET Core"),
        ["About.Lead"] = (
            "I focus on building clear, dependable web and desktop applications in the .NET ecosystem, with an emphasis on clean data modeling, server-side correctness, and maintainable code.",
            "มุ่งเน้นการพัฒนาเว็บและเดสก์ท็อปแอปพลิเคชันในระบบนิเวศ .NET ที่มีความเสถียร ให้ความสำคัญกับการออกแบบฐานข้อมูลที่ชัดเจน ความถูกต้องฝั่งเซิร์ฟเวอร์ และโค้ดที่ดูแลรักษาได้ในระยะยาว"),
        ["About.Card1Eyebrow"] = ("01 · Background", "01 · พื้นฐานการทำงาน"),
        ["About.Card1Title"] = ("Professional Background", "ประสบการณ์ด้านการพัฒนา"),
        ["About.Card1Body"] = (
            "Hands-on experience developing C# and ASP.NET applications backed by relational databases, including sports facility booking workflows and factory production status monitoring dashboards.",
            "มีประสบการณ์ลงมือพัฒนาแอปพลิเคชันด้วย C# และ ASP.NET ร่วมกับฐานข้อมูลเชิงสัมพันธ์ รวมถึงระบบจองสนามกีฬาและแดชบอร์ดติดตามสถานะการผลิตของเครื่องจักรในโรงงาน"),
        ["About.Card2Eyebrow"] = ("02 · Craft", "02 · แนวทางการพัฒนา"),
        ["About.Card2Title"] = ("Development Approach", "หลักการทำงาน"),
        ["About.Card2Body"] = (
            "Keep controllers thin, separate domain models from form ViewModels, enforce validation and authorization on the server, and verify schema and service behavior with automated xUnit tests.",
            "ออกแบบ Controller ให้กระชับ แยก Domain Entity ออกจาก ViewModel ตรวจสอบความถูกต้องและสิทธิ์การเข้าถึงฝั่งเซิร์ฟเวอร์ พร้อมเขียน Automated Test ด้วย xUnit เพื่อยืนยันความถูกต้องของสคีมาและ Service"),
        ["About.Card3Eyebrow"] = ("03 · Growth", "03 · ความสนใจด้านเทคนิค"),
        ["About.Card3Title"] = ("Technical Interests", "ความสนใจทางเทคนิค"),
        ["About.Card3Body"] = (
            "ASP.NET Core architecture, Entity Framework Core query design, SQL Server indexing and migrations, application security best practices, and pragmatic full-stack MVC development.",
            "สถาปัตยกรรม ASP.NET Core, การเขียน Query บน Entity Framework Core, การทำ Index และ Migration บน SQL Server, ความปลอดภัยของเว็บแอปพลิเคชัน และการพัฒนา Full-stack MVC อย่างมีประสิทธิภาพ"),
        ["About.ExploreProjects"] = ("Explore Projects", "ดูผลงานโปรเจกต์"),
        ["About.ViewExperience"] = ("View Experience", "ดูประสบการณ์ทำงาน"),
        ["About.ContactMe"] = ("Contact Me", "ติดต่อผม"),

        // Experience Page
        ["Exp.Eyebrow"] = ("Career", "เส้นทางอาชีพ"),
        ["Exp.Heading"] = ("Experience", "ประสบการณ์ทำงาน"),
        ["Exp.Subtitle"] = ("Work experience and engineering responsibilities loaded from the portfolio database.", "ประวัติการทำงานและหน้าที่ความรับผิดชอบด้านวิศวกรรมซอฟต์แวร์ ดึงข้อมูลจากฐานข้อมูลพอร์ตโฟลิโอ"),
        ["Exp.EmptyTitle"] = ("No experience entries yet", "ยังไม่มีข้อมูลประสบการณ์ทำงาน"),
        ["Exp.EmptyBody"] = ("Verified experience entries will appear here once added via the admin dashboard.", "รายการประสบการณ์ทำงานที่ตรวจสอบแล้วจะแสดงที่นี่เมื่อเพิ่มผ่านระบบหลังบ้าน"),
        ["Exp.Present"] = ("Present", "ปัจจุบัน"),

        // Education
        ["Edu.Eyebrow"] = ("Academic Background", "ประวัติการศึกษา"),
        ["Edu.Heading"] = ("Education", "การศึกษา"),
        ["Edu.Gpa"] = ("GPA", "เกรดเฉลี่ย"),
        ["Edu.EmptyTitle"] = ("No education entries yet", "ยังไม่มีข้อมูลประวัติการศึกษา"),
        ["Edu.EmptyBody"] = ("Verified education history will appear here once added via the admin dashboard.", "ประวัติการศึกษาจะแสดงที่นี่เมื่อเพิ่มผ่านระบบจัดการหลังบ้าน"),
        ["Admin.Education"] = ("Education", "การศึกษา"),

        // Contact Page
        ["Contact.Eyebrow"] = ("Contact", "ติดต่อ"),
        ["Contact.Heading"] = ("Get in Touch", "ส่งข้อความติดต่อ"),
        ["Contact.Intro"] = (
            "Have a question about a project, technical architecture, or a C# / .NET developer role? Send a message using the form and it will be stored directly for review.",
            "หากมีคำถามเกี่ยวกับโปรเจกต์ สถาปัตยกรรมระบบ หรือโอกาสงานตำแหน่ง C# / .NET Developer สามารถส่งข้อความผ่านแบบฟอร์มด้านข้างได้เลยครับ"),
        ["Contact.ResponseTitle"] = ("Response Details", "ข้อมูลการติดต่อกลับ"),
        ["Contact.ResponseBody"] = (
            "Please include your email address and context so I can follow up clearly. All submissions are validated on the server.",
            "กรุณาระบุอีเมลและรายละเอียดเพื่อความสะดวกในการติดต่อกลับ ข้อความทุกฉบับผ่านการตรวจสอบความถูกต้องฝั่งเซิร์ฟเวอร์ก่อนบันทึก"),
        ["Contact.NameLabel"] = ("Name", "ชื่อของคุณ"),
        ["Contact.NamePlaceholder"] = ("Your name", "ชื่อ-นามสกุล หรือชื่อผู้ติดต่อ"),
        ["Contact.EmailLabel"] = ("Email", "อีเมล"),
        ["Contact.SubjectLabel"] = ("Subject", "หัวข้อ"),
        ["Contact.SubjectPlaceholder"] = ("Role inquiry or project question", "เช่น สอบถามเรื่องตำแหน่งงาน หรือโปรเจกต์"),
        ["Contact.MessageLabel"] = ("Message", "ข้อความ"),
        ["Contact.MessagePlaceholder"] = ("Write your message (at least 10 characters)...", "พิมพ์รายละเอียดข้อความของคุณ (อย่างน้อย 10 ตัวอักษร)..."),
        ["Contact.Submit"] = ("Send Message", "ส่งข้อความ"),
        ["Contact.SuccessMessage"] = ("Thank you for reaching out. Your message has been received.", "ขอบคุณที่ติดต่อเข้ามา ระบบได้รับข้อความของคุณเรียบร้อยแล้วครับ"),

        // Errors
        ["Error.404Title"] = ("Page not found", "ไม่พบหน้าที่คุณต้องการ"),
        ["Error.404Body"] = ("The page you requested does not exist or may have been moved.", "ไม่พบหน้าเว็บที่คุณระบุ หรืออาจถูกย้ายไปยังที่อยู่อื่นแล้ว"),
        ["Error.500Title"] = ("Something went wrong", "เกิดข้อผิดพลาดของระบบ"),
        ["Error.500Body"] = ("An unexpected error occurred while processing your request. Please try again later.", "เกิดข้อผิดพลาดที่ไม่คาดคิดระหว่างประมวลผลคำขอของคุณ กรุณาลองใหม่อีกครั้งภายหลัง"),
        ["Error.BackHome"] = ("Back to Home", "กลับหน้าแรก"),
        ["Error.BrowseProjects"] = ("Browse Projects", "ดูหน้าผลงาน"),

        // Admin Chrome
        ["Admin.Title"] = ("Admin", "ผู้ดูแลระบบ"),
        ["Admin.Dashboard"] = ("Dashboard", "แดชบอร์ด"),
        ["Admin.Technologies"] = ("Technologies", "เทคโนโลยี"),
        ["Admin.Messages"] = ("Messages", "ข้อความติดต่อ"),
        ["Admin.ViewPublicSite"] = ("View Public Site", "ดูหน้าเว็บสาธารณะ"),
        ["Admin.SignOut"] = ("Sign Out", "ออกจากระบบ"),
        ["Admin.SignInTitle"] = ("Sign In", "เข้าสู่ระบบผู้ดูแล"),
        ["Admin.SignInEyebrow"] = ("Administrator Access", "สำหรับผู้ดูแลระบบ"),
        ["Admin.SignInHint"] = ("Authorized administrators only.", "อนุญาตเฉพาะผู้ดูแลระบบที่ได้รับสิทธิ์เท่านั้น"),
        ["Admin.PasswordLabel"] = ("Password", "รหัสผ่าน"),
        ["Admin.RememberMe"] = ("Remember me", "จดจำการเข้าสู่ระบบ"),
        ["Admin.AccessDeniedTitle"] = ("Access Denied", "ไม่มีสิทธิ์เข้าถึง"),
        ["Admin.AccessDeniedBody"] = ("You do not have permission to access this administrative resource.", "บัญชีของคุณไม่มีสิทธิ์เข้าถึงส่วนจัดการผู้ดูแลระบบนี้")
    };

    public string CurrentLanguage =>
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("th", StringComparison.OrdinalIgnoreCase)
            ? "th"
            : "en";

    public bool IsThai => CurrentLanguage == "th";

    public string this[string key] => Get(key);

    public string Get(string key)
    {
        if (!Strings.TryGetValue(key, out var entry))
        {
            return key;
        }

        return IsThai ? entry.Th : entry.En;
    }
}
