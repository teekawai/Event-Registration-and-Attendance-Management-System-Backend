using System.Xml;
using System.Xml.Schema;

namespace SEvent.Services.Xml;

/// <summary><c>Xml/registrations.xsd</c> nhúng trong assembly (BR-50), nạp một lần.</summary>
public static class RegistrationXmlSchema
{
    private const string ResourceName = "SEvent.Xml.registrations.xsd";

    private static readonly Lazy<byte[]> LazyBytes = new(() =>
    {
        using var stream = typeof(RegistrationXmlSchema).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"Missing embedded resource {ResourceName}.");
        using var copy = new MemoryStream();
        stream.CopyTo(copy);
        return copy.ToArray();
    });

    private static readonly Lazy<XmlSchemaSet> LazySchemaSet = new(() =>
    {
        var set = new XmlSchemaSet { XmlResolver = null };
        using var reader = XmlReader.Create(
            new MemoryStream(LazyBytes.Value),
            new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
        set.Add(null, reader);
        set.Compile();
        return set;
    });

    public static byte[] Bytes => LazyBytes.Value;

    public static XmlSchemaSet SchemaSet => LazySchemaSet.Value;
}
