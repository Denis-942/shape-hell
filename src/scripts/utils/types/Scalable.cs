using System;
using Godot;

namespace Utils.Types;

public class Scalable<TBase, TScalar>(TBase baseValue, TScalar scalarValue, Func<TBase, TScalar, TBase> scalingFunc)
{
    private TBase _base = baseValue;
    public TBase Base
    {
        get => _base;
        set
        {
            _base = value;
            BaseChanged?.Invoke(_base);
        }
    }
    public event Action<TBase> BaseChanged;

    private TScalar _scalar = scalarValue;
    public TScalar Scalar
    {
        get => _scalar;
        set
        {
            _scalar = value;
            ScalarChanged?.Invoke(_scalar);
        }
    }
    public event Action<TScalar> ScalarChanged;

    private Func<TBase, TScalar, TBase> _scalingFunc = scalingFunc;
    public Func<TBase, TScalar, TBase> ScalingFunc
    {
        get => _scalingFunc;
        set
        {
            if (value == null)
            {
                GD.PushError(Constants.ErrorMessages.NULL_ARGUMENT(nameof(value), typeof(Func<TBase, TScalar, TBase>)));
                return;
            }
            _scalingFunc = value;
        }
    }

    public TBase Scaled => ScalingFunc(Base, Scalar);


    // public static implicit operator TBase(Scalable<TBase, TScalar> scalable) => scalable.Scaled;
}
// public static class Scalable
// {
//     public static Scalable<TBase, TScalar> Create<TBase, TScalar>(
//         TBase baseValue,
//         TScalar scalarValue,
//         Func<TBase, TScalar, TBase> scalingFunc)
//     {
//         return new Scalable<TBase, TScalar>(baseValue, scalarValue, scalingFunc);
//     }
// }
