using Unity.Netcode;
using UnityEngine;

public class ExorciseManager : NetworkBehaviour
{
    [SerializeField] private GameObject exorciseEffect;
    [SerializeField] private ExorcisingEffectSystem exorcisingEffectSystem;

    private GameObject effectObject;

    private void Start()
    {
        if(!IsHost) return;

        effectObject = Instantiate(exorciseEffect);
        effectObject.GetComponent<NetworkObject>().Spawn();
    } 
    private void OnTriggerEnter(Collider collider)
    {
        if(collider.CompareTag("Monsters"))
        {
            if(IsHost)
            {
                collider.GetComponent<IExorciseable>().Exorcise();
                MonsterManager.Instance.ExorcisedMonster();
            }
            PlayExorciseEffectRpc(collider.transform.position);
        }
    }

    [Rpc(SendTo.Everyone)]
    private void PlayExorciseEffectRpc(Vector3 position)
    {
        exorcisingEffectSystem.StartPlayingEffect();
        effectObject.transform.position = position;
        effectObject.GetComponent<ExorciseEffectController>().PlayEffect();
    }
}
