using System;

namespace Utils.Types;

public class Notifying<T>(T initialValue = default)
{
    private T _value = initialValue;
    public T Value
    {
        get => _value;
        set
        {
            T old = _value;
            _value = value;
            Changed?.Invoke(_value);
            ChangedCompared?.Invoke(old, _value);
        }
    }
    public event Action<T> Changed;
    public event Action<T, T> ChangedCompared;

    public static implicit operator T(Notifying<T> notifying) => notifying.Value;

    public override string ToString() => _value?.ToString() ?? string.Empty;
}
