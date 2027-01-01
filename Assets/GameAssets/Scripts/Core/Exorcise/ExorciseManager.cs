using Unity.Netcode;
using UnityEngine;

public class ExorciseManager : NetworkBehaviour
{
    [SerializeField] private GameObject exorciseEffect;
    [SerializeField] private ExorcisingEffectSystem exorcisingEffectSystem;

    private void OnTriggerEnter(Collider collider)
    {
        if(collider.CompareTag("Monsters"))
        {
            if(IsHost)
            {
                collider.GetComponent<IExorciseable>().Exorcise();
                MonsterManager.Instance.ExorcisedMonster();
            }
            PlayExorciseEffect(collider.transform.position);
        }
    }

    private void PlayExorciseEffect(Vector3 position)
    {
        exorcisingEffectSystem.StartPlayingEffect();
        exorciseEffect.transform.position = position;
        exorciseEffect.GetComponent<ExorciseEffectController>().PlayEffect();
    }
}
