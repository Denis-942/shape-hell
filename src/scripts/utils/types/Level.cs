using System;

namespace Utils.Types;

// TODO: remove this and replace all Level occurences in other scripts with Notifying<int>
public class Level(int initialValue = 0) : Notifying<int>(initialValue)
{
    public static implicit operator int(Level level) => level.Value;

    public static Level operator +(Level level, int value) => new(level.Value + value);
    public static Level operator -(Level level, int value) => new(level.Value - value);

    public void operator +=(int value) => Value += value;
    public void operator -=(int value) => Value -= value;
    public void operator ++() => Value++;
    public void operator --() => Value--;

    public override string ToString() => Value.ToString();

    // doesnt fucking work because of how the langauge works, fuck Microslop
    // public void operator =(int value) => Value = value;
}
