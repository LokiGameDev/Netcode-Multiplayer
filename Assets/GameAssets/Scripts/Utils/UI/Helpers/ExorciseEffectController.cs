using Unity.Netcode;
using UnityEngine;

public class ExorciseEffectController : NetworkBehaviour
{
    [SerializeField] private new ParticleSystem particleSystem;

    public void PlayEffect()
    {
        particleSystem.Play();
    }
}
