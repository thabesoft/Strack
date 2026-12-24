using System.Xml.Linq;

namespace ThabeSoft.XingZheClient.Internals;


internal static class XmlExtensions
{
    extension(XElement)
    {
        public static XElement? Optional(XName name, object? value)
        {
            return value is null ? null : new XElement(name, value);
        }

        public static XElement? Optional(XName name, params object?[]? value)
        {
            if (value?.All(x => x is null) != false) return null;
            return new XElement(name, value);
        }
    }
}
