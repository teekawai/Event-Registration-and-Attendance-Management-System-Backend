using SEvent.Dtos.Xml;

namespace SEvent.Services.Xml;

public interface IRegistrationXmlService
{
    /// <summary>#52 File <c>registrations.xsd</c> (BR-50).</summary>
    XmlFileDto GetSchema();

    /// <summary>#50 Xuất mọi lượt đăng ký của sự kiện (FR-OR-13, BR-51).</summary>
    Task<XmlFileDto> ExportAsync(int eventId, CancellationToken ct);

    /// <summary>#51 Nhập danh sách đăng ký (FR-OR-14, BR-52…BR-56).</summary>
    Task<XmlImportResultDto> ImportAsync(int eventId, Stream file, long length, CancellationToken ct);
}
