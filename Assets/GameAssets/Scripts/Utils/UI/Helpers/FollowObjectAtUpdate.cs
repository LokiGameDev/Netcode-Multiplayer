using UnityEngine;

public class FollowObjectAtUpdate : MonoBehaviour
{
    [SerializeField] private GameObject followTarget;

    private void LateUpdate()
    {
        transform.position = followTarget.transform.position;
    }
}
