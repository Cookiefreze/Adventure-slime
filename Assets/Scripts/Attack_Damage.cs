using UnityEngine;

public interface IDamageable
{
    void damage(float damage);
    void knockBack(float force, Vector2 dir, float stunTime);
}

