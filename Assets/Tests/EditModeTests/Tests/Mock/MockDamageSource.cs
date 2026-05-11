using Entity;
using UnityEngine;
namespace Tests.EditModeTests.Tests.Mock
{
    public class MockDamageSource : IDamageSource
    {
        public float DamageAmount { get; set; }
        public GameObject Owner { get; set; }
    }
}