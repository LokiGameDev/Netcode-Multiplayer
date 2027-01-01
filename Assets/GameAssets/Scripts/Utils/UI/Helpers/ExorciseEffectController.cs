using UnityEngine;

public class ExorciseEffectController : MonoBehaviour
{
    [SerializeField] private ParticleSystem effect;

    public void PlayEffect()
    {
        effect.Play();
    }
}
