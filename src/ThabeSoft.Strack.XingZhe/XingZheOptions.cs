using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;

namespace ThabeSoft.Strack.XingZhe;


public sealed class XingZheOptions
{
    public static Uri DefaultBaseUri { get; } = new("https://www.imxingzhe.com/");
    public const string SelectionKey = "XingZhe";
    public const string SelectionPath = $"{StrackOptions.SelectionPath}:{SelectionKey}";


    [Url]
    public Uri BaseAddress { get; set; } = DefaultBaseUri;

    [Required(AllowEmptyStrings = false, ErrorMessage = "不可为空或空白字符")]
    public string SessionId { get; set; } = string.Empty;
}


[OptionsValidator]
internal sealed partial class XingZheClientOptionsValidator : IValidateOptions<XingZheOptions>;