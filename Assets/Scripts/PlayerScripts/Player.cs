using System;
using BaseScripts;
using Entity;
using JetBrains.Annotations; 
using PlayerScripts.States;
using UnityEngine;

namespace PlayerScripts
{
    public class Player : BaseEntity
    {
        [Header("Player stats")]
        [SerializeField] private PlayerConstants constants;
        [SerializeField] private Grounded groundCheck;
        public RuntimeStats CurrentStats => currentStats;
        public MaxStats MaxStats => maxStats;
        public PlayerConstants Constants => constants;
        public Grounded GroundCheck => groundCheck;
        
        protected override void Awake()
        {
            base.Awake();
            InitStats();
        }
        
        void InitStats()
        {
            currentStats.jumpPower = maxStats.jumpPower;
            currentStats.acceleration = maxStats.acceleration;
            currentStats.deceleration = maxStats.deceleration; 
        }
    }
}