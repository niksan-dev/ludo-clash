using System;
using UnityEngine;

public class ShowLightningEffect : MonoBehaviour
{
    [SerializeField] private LightningBolt lightningBolt;

    private void Start(){
        lightningBolt.Init(Vector3.zero,Vector3.one*2);
    }
}
