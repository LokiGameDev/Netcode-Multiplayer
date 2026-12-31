using UnityEngine;

public class MonsterSpawnTrigger : MonoBehaviour
{
    [SerializeField] private MonsterType monsterType;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private GameObject eerieEffectObject;

    private bool isSpawned = false;

    private bool canSpawnMonster = false;

    public void InitializeTheSpawnPoint(bool state)
    {
        canSpawnMonster = state;
        
        if(canSpawnMonster)
        {
            MonsterManager.Instance.MonsterCountAdd();
            eerieEffectObject.SetActive(true);
        }
    }

    public void OnTriggerEnter(Collider collider)
    {
        if(collider.CompareTag("Player") && !isSpawned && canSpawnMonster)
        {
            MonsterManager.Instance.SpawnMonster(spawnPoint, monsterType);
            isSpawned = true;
            gameObject.SetActive(false);
        }
    }
}
