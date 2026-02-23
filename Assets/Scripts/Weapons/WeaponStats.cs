using System;

namespace Weapons
{
    [Serializable]
    public class WeaponStats
    {
        public int MagazineSize { get; private set; }
        public float Damage { get; private set; }
        public float Weight { get; private set; }
        public float BulletRange { get; private set; }
        public float DamageReductionDistance { get; private set; }
        public int FireRate  { get; private set; }
        public WeaponStats(WeaponType type)
        {
            SetStatsByType(type);
        }
        private void SetStatsByType(WeaponType chosenType)
        {
            switch (chosenType)
            {
                case WeaponType.Pistol:
                {
                    MagazineSize = 12;
                    Damage = 5f;
                    Weight = 1.5f;
                    BulletRange = 15f;
                    DamageReductionDistance = 1f;
                    FireRate = 0;
                    break;           
                }
                case WeaponType.Shotgun:
                {
                    MagazineSize = 18;
                    Damage = 20f;
                    Weight = 4f;
                    BulletRange = 3f;
                    DamageReductionDistance = 1f;
                    FireRate = 0;
                    break;     
                }
                case WeaponType.Rifle:
                {
                    MagazineSize = 30;
                    Damage = 10f;
                    Weight = 3f;
                    BulletRange = 30f;
                    DamageReductionDistance = 0.5f;
                    FireRate = 10;
                    break;     
                }
                case WeaponType.SMG:
                {
                    MagazineSize = 18;
                    Damage = 3f;
                    Weight = 4f;
                    BulletRange = 3f;
                    DamageReductionDistance = 1f;
                    FireRate = 20;
                    break;     
                }
            } 
        }
    }
}