using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;
using ThabeSoft.Strack.Options;

namespace ThabeSoft.Strack.XingZhe;


public sealed class XingZheOptions
{
    public static Uri DefaultBaseUri { get; } = new("https://www.imxingzhe.com/");
    public const string SelectionKey = "XingZhe";
    public const string SelectionPath = $"{StrackOptions.SelectionPath}:{SelectionKey}";


    [Url]
    public Uri BaseAddress { get; set; } = DefaultBaseUri;

    [ValidateEnumeratedItems]
    public List<CookieOptions> Cookies { get; set; } = [];


    public sealed class CookieOptions
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "不可为空或空白字符")]
        public string Name { get; set; } = string.Empty;

        [Required(AllowEmptyStrings = false, ErrorMessage = "不可为空或空白字符")]
        public string Value { get; set; } = string.Empty;

        [Required(AllowEmptyStrings = false, ErrorMessage = "不可为空或空白字符")]
        public string Domain { get; set; } = DefaultBaseUri.Host;

        [Required(AllowEmptyStrings = false, ErrorMessage = "不可为空或空白字符")]
        public string Path { get; set; } = "/";
    }
}


[OptionsValidator]
internal sealed partial class XingZheClientOptionsValidator : IValidateOptions<XingZheOptions>;