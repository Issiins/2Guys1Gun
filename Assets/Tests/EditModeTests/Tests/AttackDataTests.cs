using NUnit.Framework;
using UnityEngine;
using Entity.Enemy.Attacks;
using BaseScripts;
using System.Reflection;

public class AttackDataTests
{
    private MeleeAttackData _meleeAttack;
    private RangedAttackData _rangedAttack;
    private ExplosionAttack _explosionAttack;
    private GameObject _attacker;
    private GameObject _target;

    [SetUp]
    public void Setup()
    {
        _meleeAttack = ScriptableObject.CreateInstance<MeleeAttackData>();
        _rangedAttack = ScriptableObject.CreateInstance<RangedAttackData>();
        _explosionAttack = ScriptableObject.CreateInstance<ExplosionAttack>();
        _attacker = new GameObject("Attacker");
        _target = new GameObject("Target");
    }
    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_meleeAttack);
        Object.DestroyImmediate(_rangedAttack);
        Object.DestroyImmediate(_explosionAttack);
        Object.DestroyImmediate(_attacker);
        Object.DestroyImmediate(_target);
    }
    private void SetRange(BaseEnemyAttackData attack, float range)
    {
        typeof(BaseEnemyAttackData)
            .GetField("attackRange", BindingFlags.NonPublic | BindingFlags.Instance)
            ?.SetValue(attack, range);
    }
    [Test]
    public void Melee_CanAttack_WithinRange_ReturnsTrue()
    {
        SetRange(_meleeAttack, 2f);
        _attacker.transform.position = Vector3.zero;
        _target.transform.position = new Vector3(1f, 0f, 0f);
        Assert.IsTrue(_meleeAttack.CanAttack(_attacker.transform, _target.transform));
    }

    [Test]
    public void Melee_CanAttack_OutOfRange_ReturnsFalse()
    {
        SetRange(_meleeAttack, 2f);
        _attacker.transform.position = Vector3.zero;
        _target.transform.position = new Vector3(10f, 0f, 0f);
        Assert.IsFalse(_meleeAttack.CanAttack(_attacker.transform, _target.transform));
    }

    [Test]
    public void Melee_CanAttack_ExactlyAtRange_ReturnsTrue()
    {
        SetRange(_meleeAttack, 2f);
        _attacker.transform.position = Vector3.zero;
        _target.transform.position = new Vector3(2f, 0f, 0f);
        Assert.IsTrue(_meleeAttack.CanAttack(_attacker.transform, _target.transform));
    }

    [Test]
    public void Melee_CanAttack_SamePosition_ReturnsTrue()
    {
        SetRange(_meleeAttack, 2f);
        _attacker.transform.position = Vector3.zero;
        _target.transform.position = Vector3.zero;
        Assert.IsTrue(_meleeAttack.CanAttack(_attacker.transform, _target.transform));
    }

    [Test]
    public void Melee_CanAttack_MultipleRanges_CorrectResult(
        [Values(1f, 2f, 5f, 10f)] float range,
        [Values(0.5f, 1f, 3f, 8f)] float distance)
    {
        SetRange(_meleeAttack, range);
        _attacker.transform.position = Vector3.zero;
        _target.transform.position = new Vector3(distance, 0f, 0f);
        Assert.AreEqual(distance <= range, _meleeAttack.CanAttack(_attacker.transform, _target.transform));
    }
    [Test]
    public void Ranged_CanAttack_WithinRange_ReturnsTrue()
    {
        SetRange(_rangedAttack, 5f);
        _attacker.transform.position = Vector3.zero;
        _target.transform.position = new Vector3(3f, 0f, 0f);
        Assert.IsTrue(_rangedAttack.CanAttack(_attacker.transform, _target.transform));
    }

    [Test]
    public void Ranged_CanAttack_OutOfRange_ReturnsFalse()
    {
        SetRange(_rangedAttack, 5f);
        _attacker.transform.position = Vector3.zero;
        _target.transform.position = new Vector3(10f, 0f, 0f);
        Assert.IsFalse(_rangedAttack.CanAttack(_attacker.transform, _target.transform));
    }

    [Test]
    public void Ranged_CanAttack_MultipleRanges_CorrectResult(
        [Values(1f, 3f, 5f, 10f)] float range,
        [Values(0.5f, 2f, 4f, 8f)] float distance)
    {
        SetRange(_rangedAttack, range);
        _attacker.transform.position = Vector3.zero;
        _target.transform.position = new Vector3(distance, 0f, 0f);
        Assert.AreEqual(distance <= range, _rangedAttack.CanAttack(_attacker.transform, _target.transform));
    }
    
    [Test]
    public void Explosion_CanAttack_AlwaysReturnsTrue()
    {
        _attacker.transform.position = Vector3.zero;
        _target.transform.position = new Vector3(100f, 0f, 0f);
        Assert.IsTrue(_explosionAttack.CanAttack(_attacker.transform, _target.transform));
    }

    [Test]
    public void Explosion_CanAttack_AnyDistance_ReturnsTrue(
        [Values(0f, 1f, 10f, 100f, 1000f)] float distance)
    {
        _attacker.transform.position = Vector3.zero;
        _target.transform.position = new Vector3(distance, 0f, 0f);
        Assert.IsTrue(_explosionAttack.CanAttack(_attacker.transform, _target.transform));
    }
}