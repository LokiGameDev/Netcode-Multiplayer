using System.Linq;
using TMPro;
using Unity.Netcode;
using UnityEngine;

/// <summary>Finds nearby interactables and forwards the player's interaction input.</summary>
public class PlayerInteractor : NetworkBehaviour
{
    [Header("Interaction")]
    [Tooltip("Input source used to trigger interactions.")]
    [SerializeField] private InputReader inputReader;
    [Tooltip("Maximum distance at which objects can be interacted with.")]
    [SerializeField] private float interactionRange;
    [Tooltip("UI shown for the nearby interaction target.")]
    [SerializeField] private InteractionUI interactionUI;
    [Tooltip("Tracks tasks assigned to this player.")]
    [SerializeField] PlayerTaskManager playerTaskManager;
    [SerializeField] PlayerManager playerManager;
    [SerializeField] GameObject crippledUI;

    private IInteractable currentInteractable;

    private ITask currentTask;

    private bool canInteract = false;

    /// <summary>Subscribes the local player to interaction input.</summary>
    public override void OnNetworkSpawn()
    {
        playerManager.IsCrippled.OnValueChanged += PlayerCrippleStateChanged;

        crippledUI.SetActive(false);

        if(!IsOwner) return;

        canInteract = true;
        playerTaskManager = GetComponent<PlayerTaskManager>();
        playerManager = GetComponent<PlayerManager>();
        inputReader.PlayerInteractEvent += PlayerInteract;
        playerManager.IsAlive.OnValueChanged += PlayerStateChanged;
    }

    /// <summary>Unsubscribes the local player from interaction input.</summary>
    public override void OnNetworkDespawn()
    {
        playerManager.IsCrippled.OnValueChanged += PlayerCrippleStateChanged;

        if(!IsOwner) return;

        inputReader.PlayerInteractEvent -= PlayerInteract;
        playerManager.IsAlive.OnValueChanged -= PlayerStateChanged;
    }

    /// <summary>Activates the current interactable or assigned task.</summary>
    private void PlayerInteract()
    {
        if(!canInteract) return;

        if(currentTask!=null)
        {
            currentTask?.Interact();
        }
        else if(currentInteractable!=null)
        {
            if(currentInteractable.ActionName == "Revive") AchievementManager.Instance.Unlock("FIRST_REVIVE");
            currentInteractable?.Interact(OwnerClientId);
        }
    }

    /// <summary>Refreshes nearby targets and interaction UI.</summary>
    private void Update()
    {
        if(!IsOwner) return;

        if(!playerManager.IsAlive.Value) return;

        FindInteractable();
        FindTask();

        if (currentInteractable != null)
        {
            interactionUI.Show(
                currentInteractable,
                currentInteractable.GetInteractionPoint()
            );
        }

        if (currentTask != null)
        {
            interactionUI.Show(
                currentTask,
                currentTask.GetInteractionPoint()
            );
        }
        
        if(currentInteractable==null && currentTask==null)
        {
            interactionUI.Hide();
        }
    }

    /// <summary>Finds the first nearby object implementing IInteractable.</summary>
    private void FindInteractable()
    {
        currentInteractable = null;

        Collider[] colliders = Physics.OverlapSphere(
            transform.position,
            interactionRange
        );

        foreach (Collider collider in colliders)
        {
            if(collider.transform.root == transform.root) continue;

            IInteractable interactable =
                collider.GetComponent<IInteractable>();

            if (interactable != null && interactable.IsInteractable)
            {
                currentInteractable = interactable;
                break;
            }
        }
    }

    /// <summary>Finds the first nearby incomplete task assigned to this player.</summary>
    private void FindTask()
    {
        currentTask = null;

        Collider[] colliders = Physics.OverlapSphere(
            transform.position,
            interactionRange
        );

        foreach (Collider collider in colliders)
        {
            ITask task =
                collider.GetComponent<ITask>();

            if (task != null)
            {
                if(playerTaskManager.IsPlayerHaveThisTask(task.TaskId.Value) && !task.isCompleted.Value)
                {
                    currentTask = task;
                    break;
                }
            }
        }
    }

    private void PlayerCrippleStateChanged(bool oldValue, bool newValue)
    {
        canInteract = !newValue;
        crippledUI.SetActive(newValue);
    }

    private void PlayerStateChanged(bool oldValue, bool newValue)
    {
        if(playerManager.IsAlive.Value) return;

        currentInteractable = null;
        currentTask = null;
        interactionUI.Hide();
    }

    /// <summary>Draws the interaction range in the Scene view.</summary>
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }
}
