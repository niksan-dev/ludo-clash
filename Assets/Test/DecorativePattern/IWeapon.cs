using UnityEngine;

namespace Niksan.CardGame
{
    public interface IWeapon
    {
        void Fire();
        int GetAmmoCount();
    }
}
