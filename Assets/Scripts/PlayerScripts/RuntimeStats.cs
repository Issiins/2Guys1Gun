
using System;
using UnityEngine;

namespace PlayerScripts
{
    [Serializable]
    public class RuntimeStats
    {
        // No speed attribute because rigidbody has one.
        [SerializeField] public float defence;
        [SerializeField] public float jumpPower;
        [SerializeField] public float acceleration;
        [SerializeField] public float deceleration;
    }
}