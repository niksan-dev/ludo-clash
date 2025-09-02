using UnityEngine;

namespace Niksan.CardGame
{
    public abstract class WeaponDecorator : IWeapon
    {
        protected IWeapon _wrappedWeapon;

        public WeaponDecorator(IWeapon weapon)
        {
            _wrappedWeapon = weapon;
        }

        public virtual void Fire()
        {
            _wrappedWeapon.Fire();
        }

        public virtual int GetAmmoCount()
        {
            return _wrappedWeapon.GetAmmoCount();
        }
    }
}
