using System;

namespace Game.Interfaces;

public interface IDamageable
{
    public void TakeDamage(float amount);
    public void Die();
    public event Action Died;
}
