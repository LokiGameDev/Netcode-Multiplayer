using Unity.Netcode;
using UnityEngine;

public class CrippleBall : NetworkBehaviour
{
    [SerializeField] private GameObject UISprites;
    [SerializeField] private GameObject hitEffects;
    private bool isAttacked = false;
    private Monster monster;

    public void SetUp(Monster monster)
    {
        this.monster = monster;
    }
    private void Start()
    {
        hitEffects.SetActive(false);

        if(!IsHost) return;

        Destroy(gameObject, 4);
    }
    private void Update()
    {
        if(isAttacked) return;

        transform.position += transform.forward * Time.deltaTime * 10;
    }

    private void OnTriggerEnter(Collider collider)
    {
        if(collider.CompareTag("Monsters") || collider.CompareTag("Tasks") || collider.CompareTag("Triggers")) return;

        if(collider.CompareTag("Player") && !isAttacked)
        {
            if(monster!=null) monster.CrippledPlayer(collider.gameObject);
            AudioManager.Instance.Play(AudioID.PoisonBallHit);
        }
        else
        {
            AudioManager.Instance.Play(AudioID.PoisonBallImpact);
        }
        
        isAttacked = true;
        UISprites.SetActive(false);
        hitEffects.SetActive(true);

        if(IsHost) Destroy(gameObject,1);
    }
}