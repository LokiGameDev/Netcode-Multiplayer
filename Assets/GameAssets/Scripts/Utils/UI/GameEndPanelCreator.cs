using System.Collections.Generic;
using UnityEngine;

public class GameEndPanelCreator : MonoBehaviour
{
    private Dictionary<string, GameObject> playerSkins = new Dictionary<string, GameObject>();

    [Header("Skin References")]
    [Tooltip("Database containing the available player skins.")]
    [SerializeField] private SkinDatatbase skinDatatbase;
    [SerializeField] private RuntimeAnimatorController controller;
    [SerializeField] private GameObject endGameObjects;

    [SerializeField] private Transform[] playerPoints;

    private void OnEnable()
    {
        endGameObjects.SetActive(false);
    }

    public void AddPlayerSkin(string playerName, string playerSkinID)
    {
        if(!playerSkins.ContainsKey(playerName))
        {
            SkinData currentSkin = skinDatatbase.Get(playerSkinID);

            var skin = Instantiate(currentSkin.skinPrefab);

            skin.GetComponent<Animator>().runtimeAnimatorController = controller;

            skin.SetActive(false);

            playerSkins[playerName] = skin;
        }
    }
    
    public void GameEnded(GameEndState gameEndState)
    {
        endGameObjects.SetActive(true);

        int i = 0;

        foreach(var kvp in playerSkins)
        {
            kvp.Value.transform.position = playerPoints[i].position;
            kvp.Value.SetActive(true);
            string animationClipValue = i%2==0 ? gameEndState == GameEndState.Won ? "Won1" : "Lost1" : gameEndState == GameEndState.Won ? "Won2" : "Lost2";
            kvp.Value.GetComponent<Animator>().SetTrigger(animationClipValue);
            i++;
        }
    }
}

public enum GameEndState
{
    Won,
    Lost
}
