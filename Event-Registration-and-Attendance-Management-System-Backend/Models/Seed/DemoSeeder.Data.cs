using SEvent.Entities;

namespace SEvent.Models.Seed;

/// <summary>
/// Dữ liệu cố định của seed demo: người, địa điểm, sự kiện.
/// Mọi họ tên, email, số điện thoại, đơn vị và công ty đều là hư cấu, chỉ để trông giống thật; email dùng tên miền dành riêng cho ví dụ (RFC 2606).
/// Địa điểm là tòa nhà, hội trường có thật (không phải thông tin cá nhân).
/// </summary>
public sealed partial class DemoSeeder
{
    // Tài khoản đăng nhập trong kịch bản demo, Postman và tài liệu: giữ nguyên email
    private static readonly Person[] Admins =
    [
        new("admin@example.com", "Đặng Thu Hương", "Phòng Công tác Sinh viên"),
        new("bao.luongquoc@example.com", "Lương Quốc Bảo", "Trung tâm Công nghệ Thông tin"),
        new("diep.tongoc@example.com", "Tô Ngọc Diệp", "Phòng Công tác Sinh viên"),
    ];

    private static readonly Person[] Organisers =
    [
        new("organiser1@example.com", "Lê Hoàng Minh", "CLB Công nghệ Thông tin"),
        new("organiser2@example.com", "Trần Thu Hà", "Trung tâm Đào tạo Sáng tạo"),
        new("linh.doankhanh@example.com", "Đoàn Khánh Linh", "CLB Khởi nghiệp Sinh viên"),
        new("bao.hogia@example.org", "Hồ Gia Bảo", "Phòng Quan hệ Doanh nghiệp"),
        new("duyen.quachmy@example.com", "Quách Thị Mỹ Duyên", "CLB An toàn Thông tin"),
    ];

    private static readonly Person[] StaffMembers =
    [
        new("staff1@example.com", "Phạm Đức Anh", "CLB Công nghệ Thông tin"),
        new("staff2@example.com", "Vũ Ngọc Lan", "CLB Tình nguyện"),
        new("kiet.lamtuan@example.com", "Lâm Tuấn Kiệt", "CLB Khởi nghiệp Sinh viên"),
        new("ngoc.chaubao@example.net", "Châu Bảo Ngọc", "CLB Tình nguyện"),
        new("nam.trinhhoai@example.com", "Trịnh Hoài Nam", "CLB An toàn Thông tin"),
    ];

    private static readonly Person[] Speakers =
    [
        new("speaker1@example.com", "TS. Nguyễn Quang Huy", "Viện Công nghệ Số Đông Á"),
        new("speaker2@example.com", "ThS. Đỗ Thanh Tâm", "Công ty Phần mềm Sao Việt"),
        new("tue.kieuminh@example.com", "ThS. Kiều Minh Tuệ", "Công ty CP Dữ liệu Lam Sơn"),
        new("vinh.luuhoang@example.net", "KS. Lưu Hoàng Vinh", "Công ty An ninh mạng Hải Đăng"),
        new("han.phanngoc@example.org", "Phan Ngọc Hân", "Công ty CP Công nghệ Bình Minh"),
    ];

    // Người tham gia: 70 người đầu có email theo tên, 10 người cuối giữ participant71–80 cho kịch bản demo
    private static readonly string[] ParticipantNames =
    [
        "Trần Minh Khoa", "Nguyễn Thảo Vy", "Lê Gia Huy", "Phạm Khánh Linh", "Hoàng Đức Thịnh",
        "Võ Ngọc Hân", "Đỗ Quang Vinh", "Bùi Phương Thảo", "Đặng Hoàng Long", "Huỳnh Bảo Trâm",
        "Phan Nhật Minh", "Vũ Thị Hồng Nhung", "Trương Anh Dũng", "Ngô Thanh Trúc", "Dương Văn Hậu",
        "Lý Mai Phương", "Đinh Công Danh", "Mai Thu Trang", "Cao Minh Trí", "Tạ Ngọc Ánh",
        "Hà Quốc Việt", "Lương Thị Kim Oanh", "Châu Thiên Phúc", "Kiều Diễm My", "Tôn Thất Minh Hiếu",
        "Nguyễn Hoàng Yến Nhi", "Trần Đăng Khôi", "Lê Thị Bích Ngọc", "Phạm Tuấn Kiệt", "Hoàng Thị Thanh Tâm",
        "Vũ Minh Đức", "Đoàn Ngọc Quỳnh", "Nguyễn Hữu Phước", "Bạch Thị Như Ý", "Lâm Gia Bảo",
        "Phùng Thị Lan Anh", "Âu Minh Khang", "Trần Thị Mỹ Duyên", "Hồ Đắc Duy", "Nguyễn Văn Lực",
        "Lê Quỳnh Như", "Phạm Thành Đạt", "Đặng Thùy Dương", "Huỳnh Tấn Lộc", "Võ Thị Tuyết Mai",
        "Bùi Đức Mạnh", "Đỗ Khánh Vân", "Nguyễn Trọng Hiếu", "Trịnh Thị Thu Hà", "Phan Gia Khiêm",
        "Lê Hoàng Phúc", "Vương Ngọc Diệp", "Nguyễn Duy Khánh", "Tống Thị Hải Yến", "Hoàng Minh Nhật",
        "Trần Phương Uyên", "Lê Văn Thắng", "Phạm Ngọc Bích", "Mạc Tuấn Anh", "Nguyễn Thị Hoài Thương",
        "Đào Xuân Trường", "Lục Thị Thanh Hoa", "Ninh Văn Hào", "Quan Tú Anh", "Triệu Minh Hằng",
        "Thái Hoàng Sơn", "Nguyễn Kim Thoa", "Lê Thành Công", "Hứa Gia Hân", "Phạm Quốc Bảo",
        "Trần Hải Đăng", "Nguyễn Ngọc Trâm Anh", "Lê Quang Khánh", "Đỗ Thùy Linh", "Vũ Hoàng Anh",
        "Bùi Thị Ngọc Hà", "Hoàng Gia Phong", "Đặng Minh Châu", "Phan Thị Diệu Linh", "Võ Thành Nhân",
    ];

    private const int NamedParticipantCount = 70;

    private static readonly string[] EmailDomains = ["example.com", "example.com", "example.net", "example.org"];

    // Đầu số di động Việt Nam đang dùng
    private static readonly string[] PhonePrefixes =
    [
        "032", "033", "034", "035", "036", "037", "038", "039", "070", "076", "077", "078", "079",
        "081", "082", "083", "084", "085", "086", "088", "089", "090", "091", "093", "094", "096", "097", "098",
    ];

    // Địa chỉ ghi theo quận/huyện như cách thường dùng
    private static readonly VenueSeed[] VenueSeeds =
    [
        new("Hội trường C2 – Đại học Bách khoa Hà Nội", "1 Đại Cồ Việt, Hai Bà Trưng, Hà Nội", 600),
        new("Thư viện Tạ Quang Bửu – Đại học Bách khoa Hà Nội", "1 Đại Cồ Việt, Hai Bà Trưng, Hà Nội", 200),
        new("Hội trường Nguyễn Văn Đạo – Đại học Quốc gia Hà Nội", "144 Xuân Thủy, Cầu Giấy, Hà Nội", 400),
        new("Trung tâm Hội nghị Quốc gia", "Đại lộ Thăng Long, Mễ Trì, Nam Từ Liêm, Hà Nội", 1000),
        new("Trung tâm Hội nghị Quốc tế", "11 Lê Hồng Phong, Ba Đình, Hà Nội", 800),
        new("GEM Center", "8 Nguyễn Bỉnh Khiêm, Đa Kao, Quận 1, TP. Hồ Chí Minh", 1000),
        new("Saigon Innovation Hub (SIHUB)", "273 Điện Biên Phủ, Võ Thị Sáu, Quận 3, TP. Hồ Chí Minh", 150),
        new("Trung tâm Hội nghị White Palace", "194 Hoàng Văn Thụ, Phú Nhuận, TP. Hồ Chí Minh", 1200),
    ];

    private static readonly CategorySeed[] CategorySeeds =
    [
        new("Hội thảo", "Chia sẻ chuyên đề, nhiều diễn giả"),
        new("Workshop", "Thực hành theo nhóm nhỏ"),
        new("Khóa học", "Nhiều buổi, có bài tập"),
        new("Giao lưu", "Kết nối, hỏi đáp"),
        new("Cuộc thi", "Thi đấu theo đội, có ban giám khảo và giải thưởng"),
    ];

    // 10 sự kiện đầu giữ thứ tự, loại, ngày, trạng thái và organiser như bản cũ: id sự kiện và id phiên (1–30) không đổi,
    // vì file XML mẫu và kịch bản demo dùng sự kiện 9 "Khóa học Lập trình Web" (phiên 25–27) của organiser1.
    // Sự kiện mới thêm ở cuối. Sự kiện có lượt đăng ký phải bắt đầu trong vòng ~28 ngày tới (mở đăng ký 29 ngày trước). Mỗi sự kiện ở một ngày khác nhau nên không trùng địa điểm (BR-19).
    private static readonly EventPlan[] Plans =
    [
        new(
            "Hội thảo Chuyển đổi số trong giáo dục đại học", 0, -80, EventStatus.Completed, Organiser: 0, Venue: 0,
            "Hội thảo nhìn lại hai năm triển khai học kết hợp (blended learning) ở các trường đại học: hạ tầng LMS, học liệu số và cách đo hiệu quả học tập. "
            + "Phần thực hành hướng dẫn giảng viên và sinh viên dựng một lớp học mẫu trên Moodle. Phù hợp với giảng viên trẻ, cán bộ đào tạo và sinh viên ngành Sư phạm, CNTT.",
            ["Khai mạc: Bức tranh chuyển đổi số giáo dục", "Thực hành: Thiết kế lớp học kết hợp trên Moodle", "Tọa đàm: Dữ liệu người học và quyền riêng tư"],
            IssueCertificates: true),
        new(
            "Workshop Thiết kế UI/UX: từ wireframe đến prototype trên Figma", 1, -60, EventStatus.Completed, Organiser: 1, Venue: 6,
            "Một ngày thực hành trọn vẹn quy trình thiết kế giao diện: phỏng vấn người dùng, vẽ wireframe, dựng design system nhỏ và làm prototype có tương tác trên Figma. "
            + "Mỗi nhóm 4 người thiết kế lại một màn hình ứng dụng đặt vé và trình bày trước ban mentor. Mang theo laptop đã cài Figma (bản miễn phí là đủ).",
            ["Nguyên lý UX và nghiên cứu người dùng", "Thực hành nhóm: wireframe và prototype", "Trình bày sản phẩm và nhận xét"],
            IssueCertificates: true),
        new(
            "Khóa học Phân tích dữ liệu với Python và Power BI", 2, -45, EventStatus.Completed, Organiser: 0, Venue: 1,
            "Khóa học cấp tốc cho người mới: làm sạch dữ liệu bằng pandas, trực quan hóa bằng matplotlib và dựng dashboard doanh số trên Power BI Desktop. "
            + "Bộ dữ liệu thực hành là doanh số bán lẻ 12 tháng (đã ẩn danh). Yêu cầu biết Excel cơ bản; không cần biết lập trình trước.",
            ["Python và pandas cho người mới", "Thực hành: làm sạch và trực quan hóa dữ liệu", "Dựng dashboard trên Power BI"]),
        new(
            "Hội thảo An toàn thông tin: phòng chống lừa đảo trực tuyến", 0, -30, EventStatus.Completed, Organiser: 1, Venue: 4,
            "Các hình thức lừa đảo phổ biến nhất năm qua: giả danh cơ quan nhà nước, việc nhẹ lương cao, đầu tư tiền ảo, chiếm đoạt tài khoản mạng xã hội. "
            + "Chuyên gia phân tích từng kịch bản thật đã được ẩn danh, hướng dẫn bật xác thực hai lớp, nhận diện đường link giả mạo và cách xử lý khi đã lỡ chuyển tiền.",
            ["Toàn cảnh lừa đảo trực tuyến", "Thực hành: nhận diện email và đường link giả mạo", "Hỏi đáp: xử lý khi bị lừa đảo"],
            IssueCertificates: true),
        new(
            "Giao lưu Khởi nghiệp sinh viên: gọi vốn vòng hạt giống", 3, -20, EventStatus.Cancelled, Organiser: 0, Venue: 6,
            "Buổi giao lưu giữa các nhóm khởi nghiệp sinh viên và nhà đầu tư thiên thần: cách định giá startup giai đoạn đầu, chuẩn bị pitch deck 10 trang và những câu hỏi nhà đầu tư hay hỏi. "
            + "Năm nhóm được chọn trước sẽ pitch trực tiếp 5 phút và nhận góp ý.",
            ["Gọi vốn hạt giống: nhà đầu tư nhìn vào đâu", "Pitch trực tiếp và góp ý", "Kết nối nhà đầu tư"]),
        new(
            "Workshop Kiểm thử phần mềm tự động với Playwright", 1, 3, EventStatus.RegistrationClosed, Organiser: 1, Venue: 1,
            "Viết kiểm thử end-to-end cho một ứng dụng web thật bằng Playwright và TypeScript: chọn locator ổn định, mock API, chạy song song và tích hợp vào GitHub Actions. "
            + "Dành cho sinh viên năm 3–4 và tester mới đi làm. Mang laptop đã cài Node.js 20 trở lên.",
            ["Tổng quan kiểm thử tự động", "Thực hành: viết test end-to-end với Playwright", "Đưa test vào CI và hỏi đáp"]),
        new(
            "Hội thảo AI ứng dụng trong doanh nghiệp vừa và nhỏ", 0, 10, EventStatus.Published, Organiser: 0, Venue: 5,
            "Doanh nghiệp vừa và nhỏ dùng AI tạo sinh thế nào cho hiệu quả: chatbot chăm sóc khách hàng, tự động hóa báo cáo, tóm tắt hợp đồng. "
            + "Diễn giả chia sẻ chi phí thật, các rủi ro về dữ liệu và bản quyền, cùng lộ trình triển khai 90 ngày. Phù hợp với chủ doanh nghiệp, quản lý và sinh viên kinh tế, CNTT.",
            ["AI tạo sinh: cơ hội và rủi ro", "Thực hành: xây chatbot hỏi đáp từ tài liệu nội bộ", "Tọa đàm: lộ trình triển khai 90 ngày"]),
        new(
            "Ngày hội Giao lưu Doanh nghiệp và Sinh viên CNTT", 3, 15, EventStatus.Published, Organiser: 1, Venue: 3,
            "Gặp gỡ đại diện tuyển dụng của các công ty phần mềm, fintech và thương mại điện tử. "
            + "Sinh viên được xem CV miễn phí, phỏng vấn thử 15 phút và tìm hiểu các chương trình thực tập. Nhớ mang theo CV in sẵn và trang phục lịch sự.",
            ["Khai mạc và giới thiệu doanh nghiệp", "Phỏng vấn thử và xem CV", "Kết nối tuyển dụng và thực tập"]),
        new(
            "Khóa học Lập trình Web", 2, 20, EventStatus.Published, Organiser: 0, Venue: 0,
            "Khóa học một ngày xây ứng dụng web hoàn chỉnh: giao diện React và TypeScript gọi REST API viết bằng ASP.NET Core, lưu dữ liệu trên SQL Server. "
            + "Buổi sáng học nền tảng, buổi trưa code theo nhóm nhỏ có mentor kèm, buổi chiều triển khai lên máy chủ và chữa bài. Yêu cầu biết HTML, CSS và một ngôn ngữ lập trình bất kỳ.",
            ["Nền tảng: React gọi REST API", "Thực hành nhóm: xây ứng dụng quản lý công việc", "Triển khai và chữa bài"]),
        new(
            "Workshop DevOps nhập môn: Docker và CI/CD với GitHub Actions", 1, 35, EventStatus.Draft, Organiser: 1, Venue: 6,
            "Đóng gói ứng dụng bằng Docker, viết docker compose cho môi trường nhiều dịch vụ và dựng pipeline CI/CD trên GitHub Actions để tự build, test và deploy. "
            + "Dành cho sinh viên đã biết lập trình web cơ bản.",
            ["Docker từ con số 0", "Thực hành: docker compose và pipeline CI/CD", "Hỏi đáp và chữa bài"]),

        // Sự kiện thêm (id 11 trở đi)
        new(
            "Hackathon Sinh viên: giải pháp số cho đô thị xanh", 4, -100, EventStatus.Completed, Organiser: 2, Venue: 3,
            "Cuộc thi lập trình 8 tiếng theo đội 3–5 người, đề bài công bố tại chỗ xoay quanh giao thông, rác thải và tiết kiệm năng lượng đô thị. "
            + "Ban giám khảo gồm giảng viên và kỹ sư doanh nghiệp chấm theo tính sáng tạo, khả năng triển khai và phần trình bày. Ba đội dẫn đầu nhận giải thưởng và suất ươm tạo.",
            ["Công bố đề bài và lập đội", "Thi đấu và mentor hỗ trợ", "Chung kết trình bày và trao giải"],
            IssueCertificates: true),
        new(
            "Tọa đàm Định hướng nghề nghiệp ngành Khoa học dữ liệu", 3, -70, EventStatus.Completed, Organiser: 3, Venue: 2,
            "Các anh chị đang làm Data Analyst, Data Engineer và Machine Learning Engineer chia sẻ công việc hằng ngày, mức lương khởi điểm và kỹ năng cần chuẩn bị từ năm 2. "
            + "Phần cuối là hỏi đáp mở và gợi ý lộ trình tự học trong 6 tháng.",
            ["Một ngày làm việc của người làm dữ liệu", "Kỹ năng và lộ trình tự học", "Hỏi đáp mở"],
            IssueCertificates: true),
        new(
            "Workshop Viết CV và phỏng vấn kỹ thuật cho sinh viên IT", 1, -52, EventStatus.Completed, Organiser: 3, Venue: 1,
            "Chuyên viên tuyển dụng hướng dẫn viết CV một trang theo chuẩn ATS, trình bày dự án cá nhân và trả lời câu hỏi hành vi theo mô hình STAR. "
            + "Buổi chiều có phỏng vấn thử với kỹ sư phần mềm, mỗi bạn nhận nhận xét riêng.",
            ["CV một trang chuẩn ATS", "Thực hành: phỏng vấn thử theo cặp", "Nhận xét và hỏi đáp"],
            IssueCertificates: true),
        new(
            "Cuộc thi CTF An toàn thông tin cho sinh viên", 4, -38, EventStatus.Completed, Organiser: 4, Venue: 0,
            "Cuộc thi Capture The Flag theo hình thức Jeopardy với các nhóm đề Web, Mật mã, Dịch ngược và Forensics. "
            + "Thi theo đội tối đa 4 người trên hạ tầng do ban tổ chức cung cấp. Trước giờ thi có buổi hướng dẫn nhanh cho đội lần đầu tham gia.",
            ["Hướng dẫn luật thi và làm quen hạ tầng", "Vòng thi chính", "Chữa đề và trao giải"],
            IssueCertificates: true),
        new(
            "Hội thảo Điện toán đám mây và kiến trúc microservices", 0, -10, EventStatus.Completed, Organiser: 0, Venue: 7,
            "Khi nào nên tách microservices và khi nào nên giữ monolith; thiết kế giao tiếp giữa dịch vụ, quan sát hệ thống (logging, tracing) và tối ưu chi phí đám mây. "
            + "Có phần demo triển khai một hệ thống đặt hàng nhỏ lên Kubernetes.",
            ["Monolith hay microservices", "Demo: triển khai lên Kubernetes", "Tối ưu chi phí và hỏi đáp"]),
        new(
            "Khóa học Bảo mật ứng dụng web theo OWASP Top 10", 2, 7, EventStatus.Published, Organiser: 4, Venue: 2,
            "Tìm hiểu và tự tay khai thác rồi vá các lỗ hổng trong OWASP Top 10 như SQL Injection, XSS, kiểm soát truy cập sai và SSRF trên ứng dụng mẫu dựng sẵn. "
            + "Học viên cần biết lập trình web cơ bản và mang laptop có cài Docker.",
            ["OWASP Top 10 và mô hình mối đe dọa", "Thực hành: khai thác và vá lỗ hổng", "Kiểm thử bảo mật trong quy trình phát triển"]),
        new(
            "Ngày hội Khởi nghiệp và Đổi mới sáng tạo", 3, 25, EventStatus.Published, Organiser: 2, Venue: 5,
            "Triển lãm sản phẩm của các nhóm khởi nghiệp sinh viên, tọa đàm cùng nhà sáng lập và quỹ đầu tư, và khu kết nối giữa các nhóm đang tìm thành viên. "
            + "Khách tham quan được bình chọn sản phẩm yêu thích nhất.",
            ["Khai mạc và triển lãm sản phẩm", "Tọa đàm cùng nhà sáng lập", "Kết nối đồng sáng lập"]),
        new(
            "Workshop Git và làm việc nhóm trên GitHub", 1, 28, EventStatus.Published, Organiser: 1, Venue: 6,
            "Dùng Git đúng cách khi làm đồ án nhóm: nhánh tính năng, viết commit rõ ràng, mở Pull Request, review code và xử lý xung đột. "
            + "Mỗi nhóm thực hành trên một repository chung có sẵn lỗi để sửa.",
            ["Git căn bản và quy trình nhánh", "Thực hành: Pull Request và review code", "Xử lý xung đột và hỏi đáp"]),
        new(
            "Hội thảo Blockchain và truy xuất nguồn gốc nông sản", 0, 42, EventStatus.Draft, Organiser: 3, Venue: 4,
            "Ứng dụng blockchain và mã QR để truy xuất nguồn gốc nông sản từ vùng trồng đến siêu thị, các mô hình đã thí điểm và bài toán chi phí cho hợp tác xã.",
            ["Blockchain cho chuỗi cung ứng", "Thực hành: quét và kiểm tra mã truy xuất", "Tọa đàm: chi phí và khả năng nhân rộng"]),
        new(
            "Khóa học Lập trình di động với Flutter", 2, 22, EventStatus.Published, Organiser: 2, Venue: 7,
            "Xây ứng dụng di động chạy được trên cả Android và iOS bằng Flutter: bố cục giao diện, quản lý trạng thái, gọi API và đóng gói bản cài đặt. "
            + "Cuối khóa mỗi học viên có một ứng dụng ghi chú hoàn chỉnh.",
            ["Dart và Flutter căn bản", "Thực hành: xây ứng dụng ghi chú", "Gọi API, đóng gói và chữa bài"]),
    ];

    private static readonly string[] Comments =
    [
        "Nội dung rất thực tế, áp dụng được ngay.",
        "Diễn giả nói dễ hiểu, ví dụ sát thực tế.",
        "Phòng hơi lạnh, còn lại ổn.",
        "Mong có thêm thời gian hỏi đáp.",
        "Tài liệu chia sẻ đầy đủ, có link slide sau buổi.",
        "Hơi dài, nên chia nhỏ phần thực hành.",
        "Ban tổ chức hỗ trợ check-in nhanh, chỗ ngồi thoải mái.",
        "Phần thực hành nhóm rất hay nhưng mentor hơi ít.",
        "Âm thanh cuối hội trường nghe chưa rõ.",
        "Mong lần sau có thêm buổi nâng cao.",
    ];

    private sealed record Person(string Email, string FullName, string? Organization);

    private sealed record VenueSeed(string Name, string Address, int Capacity);

    private sealed record CategorySeed(string Name, string Description);

    private sealed record EventPlan(
        string Name,
        int Category,
        int DayOffset,
        EventStatus Status,
        int Organiser,
        int Venue,
        string Description,
        string[] Sessions,
        bool IssueCertificates = false);
}
