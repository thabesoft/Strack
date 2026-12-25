using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace ThabeSoft.Strack.Primitives;


public static class Guard
{
    // T?
    extension<T>(T? param) where T : notnull
    {
        /// <summary>
        /// 必须是 > 0 的自然数
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        [DebuggerStepThrough]
        [StackTraceHidden]
        public T Required(
            string? errorMessage = null,
            [CallerArgumentExpression(nameof(param))] string? paramName = null)
        {
            if (param is null)
                throw new ArgumentNullException(paramName, errorMessage ?? "不可为空");

            return param;
        }
    }

    // T
    extension<T>(T param) where T : notnull
    {
        /// <summary>
        /// 必须符合条件
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        [DebuggerStepThrough]
        [StackTraceHidden]
        public T Must(
            Func<T, bool> predicate,
            string? errorMessage = null,
            [CallerArgumentExpression(nameof(param))] string? paramName = null)
        {
            if (predicate(param)) return param;
            throw new ArgumentException(errorMessage ?? $"参数 '{paramName}' 不满足条件", paramName);
        }
    }

    // T : INumber<T>
    extension<T>(T param) where T : INumber<T>
    {
        /// <summary>
        /// 必须是 > 0 的自然数
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        [DebuggerStepThrough]
        [StackTraceHidden]
        public T Positive(
            string? errorMessage = null,
            [CallerArgumentExpression(nameof(param))] string? paramName = null)
        {
            if (param <= T.Zero)
                throw new ArgumentOutOfRangeException(paramName, param, errorMessage ?? "必须是>0的自然数");

            return param;
        }

        /// <summary>
        /// 非负数
        /// </summary
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        [DebuggerStepThrough]
        [StackTraceHidden]
        public T NonNegative(
            string? errorMessage = null,
            [CallerArgumentExpression(nameof(param))] string? paramName = null)
        {
            if (param < T.Zero)
                throw new ArgumentOutOfRangeException(paramName, param, errorMessage ?? "不可为负数");

            return param;
        }

        /// <summary>
        /// 在指定范围内
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        [DebuggerStepThrough]
        [StackTraceHidden]
        public T InRange(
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
        public T Defined(
            string? errorMessage = null,
            [CallerArgumentExpression(nameof(param))] string? paramName = null)
        {
            if (!Enum.IsDefined(param))
                throw new ArgumentOutOfRangeException(paramName, param, errorMessage ?? $"必须在定义的枚举中");

            return param;
        }
    }

    // T : struct
    extension<T>(T param) where T : struct
    {
        /// <summary>
        /// 必须是已定义的枚举
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        [DebuggerStepThrough]
        [StackTraceHidden]
        public T NotDefault(
            string? errorMessage = null,
            [CallerArgumentExpression(nameof(param))] string? paramName = null)
        {
            if (param.Equals(default))
                throw new ArgumentException(errorMessage ?? $"不可为默认值", paramName);

            return param;
        }
    }

    // T : string
    extension(string? param)
    {
        /// <summary>
        /// 必须是非空或非空白字符
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        [DebuggerStepThrough]
        [StackTraceHidden]
        public string NotNullOrWhiteSpace(
            string? errorMessage = null,
            [CallerArgumentExpression(nameof(param))] string? paramName = null)
        {
            if (string.IsNullOrWhiteSpace(param))
                throw new ArgumentException(errorMessage ?? $"不可为空或空白字符", paramName);

            return param;
        }
    }
}