using NUnit.Framework;
using UnityEngine;
using PlayerScripts;
using Entity;
using System.Reflection;

public class PlayerMovementTests
{
    private GameObject _go;
    private Rigidbody2D _rigidbody;
    private PlayerMovement _playerMovement;
    private MaxStats _maxStats;
    private RuntimeStats _currentStats;

    [SetUp]
    public void Setup()
    {
        _go = new GameObject();
        _rigidbody = _go.AddComponent<Rigidbody2D>();

        _maxStats = new MaxStats { speed = 5f, acceleration = 10f, deceleration = 10f, jumpPower = 5f };
        _currentStats = new RuntimeStats { acceleration = 10f, deceleration = 10f, jumpPower = 5f };

        _playerMovement = (PlayerMovement)System.Runtime.CompilerServices
            .RuntimeHelpers.GetUninitializedObject(typeof(PlayerMovement));

        var type = typeof(PlayerMovement);
        type.GetField("_transform", BindingFlags.NonPublic | BindingFlags.Instance)
            ?.SetValue(_playerMovement, _go.transform);
        type.GetField("_rigidbody", BindingFlags.NonPublic | BindingFlags.Instance)
            ?.SetValue(_playerMovement, _rigidbody);
        type.GetField("_maxStats", BindingFlags.NonPublic | BindingFlags.Instance)
            ?.SetValue(_playerMovement, _maxStats);
        type.GetField("_currentStats", BindingFlags.NonPublic | BindingFlags.Instance)
            ?.SetValue(_playerMovement, _currentStats);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_go);
    }

    [Test]
    public void FlipSprite_MovingRight_ScaleXPositive()
    {
        _playerMovement.Move(new Vector2(1f, 0f));
        Assert.Greater(_go.transform.localScale.x, 0f);
    }

    [Test]
    public void FlipSprite_MovingLeft_ScaleXNegative()
    {
        _playerMovement.Move(new Vector2(-1f, 0f));
        Assert.Less(_go.transform.localScale.x, 0f);
    }

    [Test]
    public void Move_NoInput_DoesNotFlipSprite()
    {
        var originalScale = _go.transform.localScale;
        _playerMovement.Move(Vector2.zero);
        Assert.AreEqual(originalScale, _go.transform.localScale);
    }

    [Test]
    public void Move_SpeedClamped_DoesNotExceedMaxSpeed(
        [Values(0.5f, 1f, 2f)] float direction)
    {
        _playerMovement.Move(new Vector2(direction, 0f));
        Assert.LessOrEqual(Mathf.Abs(_rigidbody.linearVelocity.x), _maxStats.speed);
    }

    [Test]
    public void Move_RightDirection_PositiveVelocity()
    {
        for (int i = 0; i < 10; i++)
            _playerMovement.Move(new Vector2(1f, 0f));
        Assert.GreaterOrEqual(_rigidbody.linearVelocity.x, 0f);
    }

    [Test]
    public void Move_LeftDirection_NegativeVelocity()
    {
        for (int i = 0; i < 10; i++)
            _playerMovement.Move(new Vector2(-1f, 0f));
        Assert.LessOrEqual(_rigidbody.linearVelocity.x, 0f);
    }
}