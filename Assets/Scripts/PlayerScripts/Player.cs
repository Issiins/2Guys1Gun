using JetBrains.Annotations; 
using PlayerScripts.States;
using UnityEngine;

namespace PlayerScripts
{
    public class Player : MonoBehaviour
    {
        [Header("Player stats")]
        [SerializeField] private PlayerRuntimeStats currentStats;
        [SerializeField] private PlayerMaxStats maxStats;
        [SerializeField] private PlayerConstants constants;
        [SerializeField] private Grounded groundCheck;
        [SerializeField, CanBeNull]  private Animator animator;
        public Rigidbody2D Rigidbody { get; private set; }
        public PlayerRuntimeStats CurrentStats => currentStats;
        public PlayerMaxStats MaxStats => maxStats;
        public PlayerConstants Constants => constants;
        public Grounded GroundCheck => groundCheck;
        

        void Awake()
        {
            Rigidbody = GetComponent<Rigidbody2D>();
            InitStats();
        }

        void InitStats()
        {
            currentStats.health = maxStats.health;
            currentStats.jumpPower = maxStats.jumpPower;
            currentStats.acceleration = maxStats.acceleration;
            currentStats.deceleration = maxStats.deceleration; 
        }

        
    }
}