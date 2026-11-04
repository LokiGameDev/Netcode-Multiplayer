using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class DeactivateAfterLifetime : NetworkBehaviour
{
    [SerializeField] private float lifeTime = 3;
    private void OnEnable()
    {
        if(IsHost)
        {
            StartCoroutine(Deactivate());
        }
    }

    private IEnumerator Deactivate()
    {
        yield return new WaitForSeconds(lifeTime);
        gameObject.SetActive(false);
    }
}
