using UnityEngine;

public abstract class WeaponAction : ScriptableObject
{
    // 使った時の動き、使えたらture、MP不足で使用できなかったらfalseを返す
    public abstract bool Use(PlayerAttack user, WeaponData weapon);
}
