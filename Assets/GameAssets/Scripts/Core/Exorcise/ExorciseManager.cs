using Unity.Netcode;
using UnityEngine;

public class ExorciseManager : NetworkBehaviour
{
    [SerializeField] private GameObject exorciseEffect;

    private GameObject effectObject;

    private void Start()
    {
        effectObject = Instantiate(exorciseEffect);
        effectObject.GetComponent<NetworkObject>().Spawn();
        effectObject.SetActive(false);
    } 
    private void OnTriggerEnter(Collider collider)
    {
        if(collider.CompareTag("Monsters"))
        {
            if(IsHost)
            {
                effectObject.transform.position = collider.transform.position;
                effectObject.SetActive(true);
                collider.GetComponent<IExorciseable>().Exorcise();

                MonsterManager.Instance.ExorcisedMonster();
            }
        }
    }
}
