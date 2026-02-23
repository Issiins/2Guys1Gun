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
        [SerializeField, CanBeNull]  private Animator animator;
        public Rigidbody2D Rigidbody { get; private set; }
        public RuntimeStats CurrentStats => currentStats;
        public MaxStats MaxStats => maxStats;
        public PlayerConstants Constants => constants;
        public Grounded GroundCheck => groundCheck;
        
        void Awake()
        {
            Rigidbody = GetComponent<Rigidbody2D>();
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