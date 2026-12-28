using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class MonsterExorcisedUIManager : NetworkBehaviour
{
    [SerializeField] private MonsterManager monsterManager;
    [SerializeField] private Transform monsterBarContainer;
    [SerializeField] private GameObject monsterUIBarPrefab;

    [Tooltip("Color applied to monster bars.")]
    [SerializeField] private Color normalColor;
    [Tooltip("Color applied to exorcised monster bars.")]
    [SerializeField] private Color exorcisedColor;

    private List<GameObject> monsterBarItems = new List<GameObject>();

    private int totalMonsterCount = 0;
    private int exorcisedMonsterCount = 0;

    private void OnEnable()
    {
        monsterManager.monsterExorcisedNetworked.OnValueChanged += MonsterGotExorcised;
    }

    private void OnDisable()
    {
        monsterManager.monsterExorcisedNetworked.OnValueChanged -= MonsterGotExorcised;
    }

    public void ChangeTheUI()
    {
        totalMonsterCount = monsterManager.monsterCountNetworked.Value;

        if(monsterBarContainer.childCount < totalMonsterCount)
        {
            int difference = totalMonsterCount - monsterBarContainer.childCount;

            for(int i = 0; i < difference; i++)
            {
                var item = Instantiate(monsterUIBarPrefab, monsterBarContainer);
                item.GetComponent<Image>().color = normalColor;
                monsterBarItems.Add(item);
            }
        }
    }

    private void ChangeUIForExorcised()
    {
        for(int i = 0; i < monsterBarContainer.childCount; i++)
        {
            if(i<exorcisedMonsterCount) monsterBarItems[i].GetComponent<Image>().color = exorcisedColor;
            else monsterBarItems[i].GetComponent<Image>().color = normalColor;
        }
    }

    private void MonsterGotExorcised(int oldValue, int newValue)
    {
        exorcisedMonsterCount = newValue;

        ChangeUIForExorcised();
    }
}
