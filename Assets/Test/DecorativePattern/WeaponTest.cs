using System;
using UnityEngine;

namespace Niksan.CardGame
{
    public class WeaponTest : MonoBehaviour
    {
        private IWeapon myGun;
        void Start()
        {
            // Start with a basic gun
             myGun = new BasicGun();
            // Add extended magazine
             myGun = new ExtendedMagazineDecorator(myGun);
            // Add a silencer
            myGun = new SilencerDecorator(myGun);

            // Add a scope
            myGun = new ScopeDecorator(myGun);

            

           
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                // Fire weapon
                myGun.Fire();   // Output: "Scoped shot 🎯" + "Pew! (Silenced)" + "Bang!"
                Debug.Log("Ammo: " + myGun.GetAmmoCount()); // 30 total (10 + 20)
            }
        }
    }
}
