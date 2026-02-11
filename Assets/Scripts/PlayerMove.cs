using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActionAsset;
    [SerializeField] private string nameOfMap;

    private InputActionMap _actionMap;
    private InputAction _moveAction;
    private InputAction _jumpAction;
    
    private Vector2 _moveAmt; // Determines which direction is going
    private Rigidbody2D _rigidbody;
    private Animator _animator;
    
    [SerializeField] private float maxSpeed = 8f;
    [SerializeField] private float acceleration = 20f;
    [SerializeField] private float deacceleration = 20f;
    [SerializeField] private float jumpSpeed = 5f;
    private void Awake()
    {
        InitActionVariables();
        _rigidbody = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
    }
    private void InitActionVariables()
    {
        _actionMap = inputActionAsset.FindActionMap(nameOfMap);
        _moveAction = _actionMap.FindAction("Move");
        _jumpAction = _actionMap.FindAction("Jump");
    }
    private void OnEnable()
    {
        _actionMap.Enable();
    }

    private void OnDisable()
    {
        _actionMap.Disable();
    }
    private void Update()
    {
        _moveAmt = _moveAction.ReadValue<Vector2>(); 
        if (_jumpAction.WasPressedThisFrame() && _rigidbody.linearVelocityY == 0)
        {
            Jump();
        }
    }

    private void FixedUpdate()
    {
        Move();
    }

    public void Jump()
    {
        _rigidbody.AddForceY(jumpSpeed, ForceMode2D.Impulse);
    }

    public void Move()
    {
        float targetSpeed = CalculateTargetSpeed();
        float clampedSpeed = Mathf.Clamp(targetSpeed, -maxSpeed, maxSpeed);
        _rigidbody.linearVelocity = new Vector2(clampedSpeed, _rigidbody.linearVelocityY);
    }
    private float CalculateTargetSpeed()
    {
        if (Mathf.Approximately(_moveAmt.x, 0f))
        {
            return ApplyDeceleration(_rigidbody.linearVelocityX);
        }
        return ApplyAcceleration(_rigidbody.linearVelocityX, _moveAmt.x);
    }
    private float ApplyDeceleration(float currentSpeed)
    {
        return Mathf.MoveTowards(currentSpeed, 0f, deacceleration * Time.deltaTime);
    }
    private float ApplyAcceleration(float currentSpeed, float direction)
    {
        return currentSpeed + acceleration * direction * Time.deltaTime;
    }
}
