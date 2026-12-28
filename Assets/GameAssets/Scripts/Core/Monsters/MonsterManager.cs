using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class MonsterManager : NetworkBehaviour
{
    [SerializeField] private List<MonsterData> monsterData;

    [Serializable]
    public class MonsterData
    {
        public MonsterType monsterType;
        public GameObject monsterPrefab;
    }

    private static MonsterManager instance;
    public static MonsterManager Instance
    {
        get
        {
            if(instance==null)
            {
                Debug.LogError("Monster manager is null");
            }
            return instance;
        }
    }

    private void Awake()
    {
        if(instance!=null && instance!=this) Destroy(this);

        if(instance==null) instance = this;
    }

    private List<NetworkObject> spawnedMonsters = new List<NetworkObject>();

    public NetworkVariable<int> monsterCountNetworked = new NetworkVariable<int>(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    public NetworkVariable<int> monsterExorcisedNetworked = new NetworkVariable<int>(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    [field:SerializeField] public int MonsterCount { get; private set; }

    [field:SerializeField] public bool AllMonsterExorcised { get; private set; } = false;

    public void SpawnMonster(Transform spawnPos, MonsterType monsterType)
    {
        if(!IsHost) return;

        NetworkObject monster = Instantiate(GetMonsterPrefab(monsterType), spawnPos.position, Quaternion.identity).GetComponent<NetworkObject>();

        monster.Spawn();

        spawnedMonsters.Add(monster);
    }

    private GameObject GetMonsterPrefab(MonsterType monsterType)
    {
        foreach(var monster in monsterData)
        {
            if(monster.monsterType == monsterType)
            {
                return monster.monsterPrefab;
            }
        }
        return null;
    }

    public void MonsterCountAdd()
    {
        if(!IsServer) return;

        MonsterCount++;
        monsterCountNetworked.Value += 1;
    }

    public void ExorcisedMonster()
    {
        if(!IsHost) return;

        monsterExorcisedNetworked.Value += 1;

        GameStateManager.Instance.MonsterExorcised(monsterExorcisedNetworked.Value);

        if(monsterExorcisedNetworked.Value >= monsterCountNetworked.Value)
        {
            AllMonsterExorcised = true;
            GameStateManager.Instance.GameFinished(GameState.GameWon);
        }
    }
}

public enum MonsterType
{
    Skeleton,
    Mage,
    Warrior,
    Crippler
}
