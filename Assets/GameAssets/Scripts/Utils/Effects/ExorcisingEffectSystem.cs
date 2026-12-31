using UnityEngine;

public class ExorcisingEffectSystem : MonoBehaviour
{
    [SerializeField] private ParticleSystem outerParticles;
    [SerializeField] private ParticleSystem innerParticles;
    [SerializeField] private GameObject circleEffect;

    public void StartPlayingEffect()
    {
        circleEffect.gameObject.SetActive(true);
        outerParticles.Play();
        innerParticles.Play();
    }
}
