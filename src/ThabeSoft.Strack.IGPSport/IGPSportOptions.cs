using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;

namespace ThabeSoft.Strack.IGPSport;


public sealed class IGPSPortOptions
{
    public static Uri DefaultBaseUri { get; } = new("https://prod.zh.igpsport.com/");
    public const string SelectionKey = "IGPSport";
    public const string SelectionPath = $"{StrackOptions.SelectionPath}:{SelectionKey}";


    [Url]
    public Uri BaseAddress { get; set; } = DefaultBaseUri;

    [Required(AllowEmptyStrings = false, ErrorMessage = "不可为空或空白字符")]
    public string Authorization { get; set; } = string.Empty;
}


[OptionsValidator]
internal sealed partial class XingZheClientOptionsValidator : IValidateOptions<IGPSPortOptions>;