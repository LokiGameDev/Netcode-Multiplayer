using Unity.Netcode;
using UnityEngine;

public class ExorciseManager : NetworkBehaviour
{
    [SerializeField] private GameObject exorciseEffect;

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
            effectObject.transform.position = collider.transform.position;
            effectObject.GetComponent<ExorciseEffectController>().PlayEffect();
        }
    }
}
