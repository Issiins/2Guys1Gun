using UnityEngine;
using System;
using UnityEngine.Serialization;

namespace PlayerScripts
{
    [Serializable]
    public class PlayerConstants
    {
        [SerializeField] public float movementVelocityThreshold = 0.1f;
    }
}