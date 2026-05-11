using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using BaseScripts;
using Mirror;

public class StateMachineTests
{
    private class TestState : BaseState
    {
        public bool Entered;
        public bool Exited;
        public int UpdateCount;
        public int FixedUpdateCount;

        public override void EnterState() => Entered = true;
        public override void ExitState() => Exited = true;
        public override void UpdateState() => UpdateCount++;
        public override void FixedUpdateState() => FixedUpdateCount++;
    }
    private class TestState2 : BaseState
    {
        public bool Entered;
        public override void EnterState() => Entered = true;
        public override void ExitState() { }
        public override void UpdateState() { }
    }
    private class TestStateMachine : BaseStateMachine { }

    private GameObject _go;
    private TestStateMachine _stateMachine;

    [SetUp]
    public void Setup()
    {
        _go = new GameObject();
        _go.AddComponent<NetworkIdentity>();
        _stateMachine = _go.AddComponent<TestStateMachine>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_go);
    }

    [UnityTest]
    public IEnumerator StateMachine_Start_CallsEnterState()
    {
        var state = new TestState();
        _stateMachine.QueueNextState(state);
        yield return null;
        Assert.IsTrue(state.Entered);
    }

    [UnityTest]
    public IEnumerator StateMachine_Update_CallsUpdateState()
    {
        var state = new TestState();
        _stateMachine.QueueNextState(state);
        yield return null;
        yield return null;
        Assert.Greater(state.UpdateCount, 0);
    }

    [UnityTest]
    public IEnumerator StateMachine_FixedUpdate_CallsFixedUpdateState()
    {
        var state = new TestState();
        _stateMachine.QueueNextState(state);
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();
        Assert.Greater(state.FixedUpdateCount, 0);
    }

    [UnityTest]
    public IEnumerator StateMachine_Transition_ExitsPreviousState()
    {
        var state1 = new TestState();
        var state2 = new TestState2();
        _stateMachine.QueueNextState(state1);
        yield return null;
        _stateMachine.QueueNextState(state2);
        yield return null;
        Assert.IsTrue(state1.Exited);
        Assert.IsTrue(state2.Entered);
    }

    [UnityTest]
    public IEnumerator StateMachine_SameStateType_DoesNotTransition()
    {
        var state1 = new TestState();
        var state2 = new TestState();
        _stateMachine.QueueNextState(state1);
        yield return null;
        _stateMachine.QueueNextState(state2);
        yield return null;
        Assert.IsFalse(state2.Entered);
    }
}