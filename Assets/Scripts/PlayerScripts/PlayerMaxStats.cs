using UnityEngine;
using System;

namespace PlayerScripts
{
    [Serializable]
    public class PlayerMaxStats
    {
        [SerializeField] public float health = 100f;
        [SerializeField] public float speed = 8f;
        [SerializeField] public float jumpPower = 5f;
        [SerializeField] public float acceleration = 50f;
        [SerializeField] public float deceleration = 50f;
    }
}