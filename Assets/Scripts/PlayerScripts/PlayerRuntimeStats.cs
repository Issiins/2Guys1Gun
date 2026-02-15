
using System;
using UnityEngine;

namespace PlayerScripts
{
    [Serializable]
    public class PlayerRuntimeStats
    {
        [SerializeField] public float health;
        [SerializeField] public float jumpPower;
        [SerializeField] public float acceleration;
        [SerializeField] public float deceleration;
    }
}