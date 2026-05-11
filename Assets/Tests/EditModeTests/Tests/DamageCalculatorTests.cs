using NUnit.Framework;
using UnityEngine;
using Entity;
using Tests.EditModeTests.Tests.Mock;

public class DamageCalculatorTests
{
    private MockHealthManager _mockManager;
    private DamageCalculator _calculator;
    private MockDamageSource _damageSource;
    private RuntimeStats _stats;

    [SetUp]
    public void Setup()
    {
        _mockManager = new MockHealthManager();
        _calculator = (DamageCalculator)System.Runtime.CompilerServices
            .RuntimeHelpers.GetUninitializedObject(typeof(DamageCalculator));
        var type = typeof(DamageCalculator);
        type.GetField("_health", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            ?.SetValue(_calculator, _mockManager);
        type.GetField("_shield", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            ?.SetValue(_calculator, _mockManager);
        type.GetField("_invincibility", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            ?.SetValue(_calculator, _mockManager);

        _damageSource = new MockDamageSource { DamageAmount = 10f };
        _stats = new RuntimeStats { defence = 0f };
    }

    [Test]
    public void ProcessHit_Invincible_NoDamageTaken()
    {
        _mockManager.Invincible = true;
        _calculator.ProcessHit(_damageSource, _stats);
        Assert.AreEqual(0f, _mockManager.LastDamageTaken);
    }

    [Test]
    public void ProcessHit_NoDamage_ZeroDamage()
    {
        _damageSource.DamageAmount = 0f;
        _calculator.ProcessHit(_damageSource, _stats);
        Assert.AreEqual(0f, _mockManager.LastDamageTaken);
    }

    [Test]
    public void ProcessHit_NoDefenseNoShield_AppliesDamageWithMultiplier()
    {
        _damageSource.DamageAmount = 10f;
        _stats.defence = 0f;
        _calculator.ProcessHit(_damageSource, _stats);
        // DamageConf * 10 = 15f
        Assert.AreEqual(15f, _mockManager.LastDamageTaken);
    }

    [Test]
    public void ProcessHit_WithDefense_ReducesDamage()
    {
        _damageSource.DamageAmount = 10f;
        _stats.defence = 10f;
        _calculator.ProcessHit(_damageSource, _stats);
        // (1.5 * 10) - (10/2) = 15 - 5 = 10
        Assert.AreEqual(10f, _mockManager.LastDamageTaken);
    }

    [Test]
    public void ProcessHit_WithShield_ShieldAbsorbsDamage()
    {
        _damageSource.DamageAmount = 10f;
        _stats.defence = 0f;
        _mockManager.Shield = 5f;
        _calculator.ProcessHit(_damageSource, _stats);
        // 15f damage - 5f shield = 10f
        Assert.AreEqual(10f, _mockManager.LastDamageTaken);
    }

    [Test]
    public void ProcessHit_ShieldAbsorbsAll_NoDamageTaken()
    {
        _damageSource.DamageAmount = 10f;
        _stats.defence = 0f;
        _mockManager.Shield = 100f;
        _calculator.ProcessHit(_damageSource, _stats);
        Assert.AreEqual(0f, _mockManager.LastDamageTaken);
    }

    [Test]
    public void ProcessHit_ShieldReducedAfterHit()
    {
        _damageSource.DamageAmount = 10f;
        _stats.defence = 0f;
        _mockManager.Shield = 10f;
        _calculator.ProcessHit(_damageSource, _stats);
        Assert.AreEqual(0f, _mockManager.Shield);
    }

    [Test]
    public void ProcessHit_MultipleHits_HealthReducesCorrectly()
    {
        _damageSource.DamageAmount = 10f;
        _stats.defence = 0f;
        _calculator.ProcessHit(_damageSource, _stats);
        _calculator.ProcessHit(_damageSource, _stats);
        Assert.AreEqual(70f, _mockManager.Health);
    }

    [Test]
    public void ProcessHit_DamageMultiplier_IsCorrect(
        [Values(5f, 10f, 20f)] float damageAmount)
    {
        _damageSource.DamageAmount = damageAmount;
        _stats.defence = 0f;
        _calculator.ProcessHit(_damageSource, _stats);
        Assert.AreEqual(damageAmount * 1.5f, _mockManager.LastDamageTaken);
    }
}