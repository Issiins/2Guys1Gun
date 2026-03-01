using UnityEngine;

namespace Entity
{
    public interface IDamageSource 
    {
        float DamageAmount { get; }
        GameObject Owner { get; }
    }
}