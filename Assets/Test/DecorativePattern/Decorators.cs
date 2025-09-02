using UnityEngine;

namespace Niksan.CardGame
{
// Silencer reduces noise
    public class SilencerDecorator : WeaponDecorator
    {
        public SilencerDecorator(IWeapon weapon) : base(weapon) { }

        public override void Fire()
        {
            UnityEngine.Debug.Log("Pew! (Silenced)");
            base.Fire();
        }
    }

// Scope improves accuracy
    public class ScopeDecorator : WeaponDecorator
    {
        public ScopeDecorator(IWeapon weapon) : base(weapon) { }

        public override void Fire()
        {
            UnityEngine.Debug.Log("Scoped shot 🎯");
            base.Fire();
        }
    }

// Extended magazine increases ammo
    public class ExtendedMagazineDecorator : WeaponDecorator
    {
        private int extraAmmo = 20;

        public ExtendedMagazineDecorator(IWeapon weapon, int _extraAmmo = 20) : base(weapon)
        {
            Debug.Log($"=======ExtendedMagazineDecorator {weapon.GetType()}==========");
            extraAmmo = _extraAmmo;
            // Inject the ammo into the gun if it's a BasicGun (or other concrete weapon)
            if (weapon is BasicGun basicGun)
            {
                Debug.Log($"=======IS Basic Gun=========={extraAmmo}=======");
                basicGun.AddAmmo(extraAmmo);
            }
        }
    }
}
