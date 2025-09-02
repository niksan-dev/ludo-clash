using UnityEngine;

namespace Niksan.CardGame
{
    public class BasicGun : IWeapon
    {
        private int ammo = 10;

        public void Fire()
        {
            if (ammo > 0)
            {
                ammo--;
                UnityEngine.Debug.Log("Bang! 🔫 Ammo left: " + ammo);
            }
            else
            {
                UnityEngine.Debug.Log("Click! (No ammo)");
            }
        }

        public int GetAmmoCount() => ammo;
        
        public void AddAmmo(int amount)
        {
            Debug.Log($"BasicGun ammo : {ammo} amount: {amount}");
            ammo += amount;
            Debug.Log($"BasicGun ammo : {ammo}");
        }
    }
}
