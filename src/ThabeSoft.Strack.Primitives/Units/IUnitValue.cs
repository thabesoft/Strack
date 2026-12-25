namespace ThabeSoft.Strack.Primitives.Units;


public interface IUnitValue<TSelf>
    where TSelf : IUnitValue<TSelf>
{
    static abstract TSelf MaxValue { get; }
    static abstract TSelf MinValue { get; }
    static abstract TSelf Zero { get; }
}
