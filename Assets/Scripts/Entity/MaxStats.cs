using System;
using UnityEngine;

namespace Entity
{
    [Serializable]
    public class MaxStats
    {
        [SerializeField] public float speed = 8f;
        [SerializeField] public float jumpPower = 5f;
        [SerializeField] public float acceleration = 50f;
        [SerializeField] public float deceleration = 50f;
    }
}