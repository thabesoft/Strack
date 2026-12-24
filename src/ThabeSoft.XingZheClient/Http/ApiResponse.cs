using System.Diagnostics;
using System.Text.Json.Serialization;
using ThabeSoft.XingZheClient.Exceptions;

namespace ThabeSoft.XingZheClient.Http;


public interface IApiResponse
{
    int Code { get; }
    string Message { get; }
}

public static class ApiResponseExtensions
{
    extension(IApiResponse response)
    {
        public bool IsSuccess => response.Code is 0 or 200;

        /// <summary>
        /// 如果错误则抛出异常
        /// </summary>
        /// <exception cref="XingZheApiException"></exception>
        [StackTraceHidden]
        [DebuggerHidden]
        public void ThrowIfFailed()
        {
            if (!response.IsSuccess)
                throw new XingZheApiException(response.Code, response.Message);
        }
    }
}

/// <summary>
/// Api响应
/// </summary>
public readonly struct ApiResponse : IApiResponse
{
    [JsonPropertyName("code")]
    public required int Code { get; init; }

    [JsonPropertyName("msg")]
    public required string Message { get; init; }
}


/// <summary>
/// Api响应
/// </summary>
public readonly struct ApiResponse<T> : IApiResponse
{
    [JsonPropertyName("code")]
    public required int Code { get; init; }

    [JsonPropertyName("msg")]
    public required string Message { get; init; }

    [JsonPropertyName("data")]
    public required T Data { get; init; }
}