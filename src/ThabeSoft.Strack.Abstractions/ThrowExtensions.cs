using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using ThabeSoft.Strack.Units;

namespace ThabeSoft.Strack;


public static class ThrowExtensions
{
    // T
    extension<T>(T param) where T : notnull
    {
        /// <summary>
        /// 不可为空
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        [DebuggerStepThrough]
        [StackTraceHidden]
        public T ThrowIfNull(
            string? errorMessage = null,
            [CallerArgumentExpression(nameof(param))] string? paramName = null)
        {
            if (param is not null) return param;
            throw new ArgumentException(errorMessage ?? $"参数 '{paramName}' 不满足条件", paramName);
        }

        /// <summary>
        /// 必须符合条件
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        [DebuggerStepThrough]
        [StackTraceHidden]
        public T ThrowIf(
            Func<T, bool> predicate,
            string? errorMessage = null,
            [CallerArgumentExpression(nameof(param))] string? paramName = null)
        {
            if (predicate(param))
                throw new ArgumentException(errorMessage ?? $"参数 '{paramName}' 不满足条件", paramName);

            return param;
        }

        /// <summary>
        /// 必须符合条件
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        [DebuggerStepThrough]
        [StackTraceHidden]
        public T ThrowIfNot(
            Func<T, bool> predicate,
            string? errorMessage = null,
            [CallerArgumentExpression(nameof(param))] string? paramName = null)
        {
            if (predicate(param)) return param;
            throw new ArgumentException(errorMessage ?? $"参数 '{paramName}' 不满足条件", paramName);
        }
    }

    // T : struct
    extension<T>(T param) where T : struct
    {
        /// <summary>
        /// 必须为默认值
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        [DebuggerStepThrough]
        [StackTraceHidden]
        public T ThrowIfNotDefault(
            string? errorMessage = null,
            [CallerArgumentExpression(nameof(param))] string? paramName = null)
        {
            if (!param.Equals(default))
                throw new ArgumentException(errorMessage ?? "必须为默认值", paramName);

            return param;
        }

        /// <summary>
        /// 不可为默认值
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        [DebuggerStepThrough]
        [StackTraceHidden]
        public T ThrowIfDefault(
            string? errorMessage = null,
            [CallerArgumentExpression(nameof(param))] string? paramName = null)
        {
            if (param.Equals(default))
                throw new ArgumentException(errorMessage ?? "不可为默认值", paramName);

            return param;
        }
    }


    // T : INumber<T>
    extension<T>(T param) where T : INumber<T>
    {
        /// <summary>
        /// 非负数
        /// </summary
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        [DebuggerStepThrough]
        [StackTraceHidden]
        public T ThrowIfNegative(
            string? errorMessage = null,
            [CallerArgumentExpression(nameof(param))] string? paramName = null)
        {
            if (param < T.Zero)
                throw new ArgumentOutOfRangeException(paramName, param, errorMessage ?? "不可为负数");

            return param;
        }

        /// <summary>
        /// 如果是 <= 0 则异常
        /// </summary
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        [DebuggerStepThrough]
        [StackTraceHidden]
        public T ThrowIfZeroNegative(
            string? errorMessage = null,
            [CallerArgumentExpression(nameof(param))] string? paramName = null)
        {
            if (param <= T.Zero)
                throw new ArgumentOutOfRangeException(paramName, param, errorMessage ?? "必须 > 0");

            return param;
        }

        /// <summary>
        /// 在指定范围内
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        [DebuggerStepThrough]
        [StackTraceHidden]
        public T ThrowIfNotInRange(
            T start,
            T stop,
            string? errorMessage = null,
            [CallerArgumentExpression(nameof(param))] string? paramName = null)
        {
            if (start > stop)
                throw new ArgumentException($"start({start}) 不能大于 stop({stop})", nameof(start));

            if (param < start || param > stop)
                throw new ArgumentOutOfRangeException(paramName, param, errorMessage ?? $"超出范围. 只能在[{start}~{stop}] 之间");

            return param;
        }
    }

    //  T : struct, Enum
    extension<T>(T param) where T : struct, Enum
    {
        /// <summary>
        /// 必须是已定义的枚举
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        [DebuggerStepThrough]
        [StackTraceHidden]
        public T ThrowIfNotDefined(
            string? errorMessage = null,
            [CallerArgumentExpression(nameof(param))] string? paramName = null)
        {
            if (!Enum.IsDefined(param))
                throw new ArgumentOutOfRangeException(paramName, param, errorMessage ?? "必须在定义的枚举中");

            return param;
        }
    }

    // string
    extension(string? param)
    {
        /// <summary>
        /// 必须是已定义的枚举
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        [DebuggerStepThrough]
        [StackTraceHidden]
        public string ThrowIfNullOrWhiteSpace(
            string? errorMessage = null,
            [CallerArgumentExpression(nameof(param))] string? paramName = null)
        {
            if (string.IsNullOrWhiteSpace(param))
                throw new ArgumentException(errorMessage ?? "不可为空或空白字符", paramName);

            return param;
        }
    }

    // Uri
    extension(Uri param)
    {
        /// <summary>
        /// 必须是 Http, Https 网址
        /// </summary
        /// <exception cref="ArgumentException"></exception>
        [DebuggerStepThrough]
        [StackTraceHidden]
        public Uri ThrowIfNotHttpOrHttpsUrl(
            string? errorMessage = null,
            [CallerArgumentExpression(nameof(param))] string? paramName = null)
        {
            if (param.Scheme == Uri.UriSchemeHttp || param.Scheme == Uri.UriSchemeHttps)
                return param;

            throw new ArgumentException(errorMessage ?? "不是有效的Http,Https网址", paramName);
        }
    }
}


public static class UnitValueThrowExtensions
{
    // T : IUnitValue<T>
    extension<T>(T param) where T :
        struct, IUnitValue<T>, IComparisonOperators<T, T, bool>
    {
        /// <summary>
        /// 非负数
        /// </summary
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        [DebuggerStepThrough]
        [StackTraceHidden]
        public T ThrowIfNegative(
            string? errorMessage = null,
            [CallerArgumentExpression(nameof(param))] string? paramName = null)
        {
            if (param < T.Zero)
                throw new ArgumentOutOfRangeException(paramName, param, errorMessage ?? "不可为负数");

            return param;
        }
    }
}