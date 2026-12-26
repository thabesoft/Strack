namespace ThabeSoft.Strack.XingZhe.Models;


internal interface IQueryParameters
{
    IEnumerable<KeyValuePair<string, string>> ToQueryParameters();
}

internal static class UrlQueryExtensions
{
    extension(IQueryParameters urlQuery)
    {
        public string ToQueryString()
        {
            var items = urlQuery.ToQueryParameters()
                .Select(x => $"{EscapeDataString(x.Key)}={EscapeDataString(x.Value)}");

            return string.Join("&", items);

            static string EscapeDataString(string value) => Uri.EscapeDataString(value);
        }
    }
}