using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class CripplerMonster : Monster
{
    [SerializeField] private CrippleBall crippleBallPrefab;
    [SerializeField] private Transform attackPoint;

    [SerializeField] private float facingEnemySpeed = 180;

    private Coroutine coroutine;

    private List<ulong> crippledPlayers = new List<ulong>();

    protected override void Attack()
    {
        if(!canAttack || isDead) return;

        if(coroutine!=null) StopCoroutine(coroutine);

        coroutine = StartCoroutine(ShootThePoison());

        base.Attack();
    }

    private IEnumerator ShootThePoison()
    {   
        while (true)
        {
            Vector3 direction = currentTarget.position - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.01f)
                break;

            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                facingEnemySpeed * Time.deltaTime
            );

            if (Quaternion.Angle(transform.rotation, targetRotation) < 1f)
            {
                transform.rotation = targetRotation;
                break;
            }

            yield return null;
        }

        CrippleBall ball = Instantiate(crippleBallPrefab, attackPoint.position, Quaternion.identity);
        ball.SetUp(this);
        ball.gameObject.transform.LookAt(new Vector3(currentTarget.position.x, ball.transform.position.y, currentTarget.position.z));

        GameStateManager.Instance.PlayAudioClientRpc(AudioID.MageShoot, transform.position);

        NetworkObject obj = ball.GetComponent<NetworkObject>();
        obj.Spawn();

        coroutine = null;
    }

    public override void CrippledPlayer(GameObject player)
    {
        if(!IsHost) return;
        
        if(player.GetComponent<PlayerManager>().IsCrippled.Value) return;
        
        Debug.Log($"Crippled player: {player.GetComponent<PlayerManager>().PlayerName.Value}");

        GameStateManager.Instance.CrippledPlayerRpc(player.GetComponent<NetworkObject>().OwnerClientId);

        ulong playerID = player.GetComponent<NetworkObject>().OwnerClientId;

        if(!crippledPlayers.Contains(playerID))
        {
            crippledPlayers.Add(playerID);
        }
    }

    
    public override void Exorcise()
    {
        CureAllCrippledPlayers();

        base.Exorcise();
    }

    private void CureAllCrippledPlayers()
    {
        if(!IsHost) return;
        
        foreach(var player in crippledPlayers)
        {
            GameStateManager.Instance.CrippleCurePlayerRpc(player);
        }

        crippledPlayers.Clear();
    }
}
