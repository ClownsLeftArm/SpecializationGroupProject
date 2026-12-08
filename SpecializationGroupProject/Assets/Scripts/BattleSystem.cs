using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public enum BattleState
{
    PlayerTurn,
    EnemyTurn,
    Won,
    Lost,
    OutOfCombat
}

public class BattleSystem : MonoBehaviour
{
    [Serializable]
    public enum DungeonTier
    {
        Tier1,
        Tier2,
        Tier3
    }

    public BattleState state;
    public DungeonTier dungeonTier;

    public GameObject player;
    [SerializeField]
    List<Enemy> tier1Enemies = new List<Enemy>();
    [SerializeField]
    List<Enemy> tier2Enemies = new List<Enemy>();
    [SerializeField]
    List<Enemy> tier3Enemies = new List<Enemy>();

    List<Enemy> defeatedEnemies = new List<Enemy>();

    public GameObject outputBox;
    public GameObject textObject;
    public GameObject dungeonButton;

    Player playerUnit;
    Enemy enemyUnit;

    [SerializeField]
    List<Message> messageList = new List<Message>();

    void Start()
    {
        state = BattleState.OutOfCombat;
    }

    private void StartBattle(DungeonTier tier)
    {
        SendMessageToLog("You have entered the dungeon!", Color.lightBlue);

        playerUnit = player.GetComponent<Player>();

        switch (dungeonTier)
        {
            case DungeonTier.Tier1:
                enemyUnit = tier1Enemies[0].GetComponent<Enemy>();
                enemyUnit.SetHealth();
                break;
            case DungeonTier.Tier2:
                enemyUnit = tier2Enemies[0].GetComponent<Enemy>();
                enemyUnit.SetHealth();
                break;
            case DungeonTier.Tier3:
                enemyUnit = tier3Enemies[0].GetComponent<Enemy>();
                enemyUnit.SetHealth();
                break;
        }

        state = BattleState.PlayerTurn;
        PlayerTurn();
    }

    public void EnterDungeon(DungeonTierDecision chosenTier)
    {
        StartBattle(dungeonTier);
    }

    private void PlayerTurn()
    {
        StartCoroutine(PlayerAttack());
    }

    private IEnumerator PlayerAttack()
    {
        SendMessageToLog("The player attacks " + enemyUnit.enemyName + "!", Color.lightBlue);

        yield return new WaitForSeconds(1f);

        bool isDead = enemyUnit.TakeDamage(playerUnit.Damage);
        SendMessageToLog("The Player did " + playerUnit.Damage + " DMG!", Color.green);
        Debug.Log(enemyUnit.enemyName + ": " + enemyUnit.CurrentHealth + "/" + enemyUnit.MaxHealth);

        yield return new WaitForSeconds(2f);

        if (isDead)
        {
            defeatedEnemies.Add(tier1Enemies[0]);
            tier1Enemies.RemoveAt(0);

            if (tier1Enemies.Count == 0)
            {
                state = BattleState.Won;
                EndBattle();
            }
            else
            {
                StartBattle(dungeonTier);
            }
        }
        else
        {
            state = BattleState.EnemyTurn;
            EnemyTurn();
        }
    }

    private void EnemyTurn()
    {
        StartCoroutine(EnemyAttack());
    }

    private IEnumerator EnemyAttack()
    {
        SendMessageToLog(enemyUnit.enemyName + " attacks the player!", Color.lightBlue);

        yield return new WaitForSeconds(1f);

        bool isDead = playerUnit.TakeDamage(enemyUnit.Damage);
        SendMessageToLog(enemyUnit.enemyName + " did " + enemyUnit.Damage + " DMG!", Color.red);
        Debug.Log("Player: " + playerUnit.CurrentHealth + "/" + playerUnit.maxHealth);
        
        yield return new WaitForSeconds(2f);

        if (isDead)
        {
            state = BattleState.Lost;
            EndBattle();
        }
        else
        {
            state = BattleState.PlayerTurn;
            PlayerTurn();
        }
    }

    private void EndBattle()
    {
        if (state == BattleState.Won)
        {
            SendMessageToLog("You won the battle!", Color.lightGreen);
        }
        else if (state == BattleState.Lost)
        {
            SendMessageToLog("You lost the battle ;(", Color.darkRed);
        }

        dungeonButton.SetActive(true);

        foreach (var enemy in defeatedEnemies)
        {
            switch (dungeonTier)
            {
                case DungeonTier.Tier1:
                    tier1Enemies.Add(enemy);
                    break;

                case DungeonTier.Tier2:
                    tier2Enemies.Add(enemy);
                    break;

                case DungeonTier.Tier3:
                    tier3Enemies.Add(enemy);
                    break;
            }
        }
        defeatedEnemies.Clear();
    }

    public void SendMessageToLog(string textToSend, Color color)
    {
        Message newMessage = new Message();

        newMessage.text = textToSend;
        GameObject newText = Instantiate(textObject, outputBox.transform);

        newMessage.textMessageObject = newText.GetComponent<TMP_Text>();
        newMessage.textMessageObject.text = newMessage.text;
        newMessage.textMessageObject.color = color;

        messageList.Add(newMessage);
    }
}

[System.Serializable]
public class Message
{
    public string text;
    public TMP_Text textMessageObject;
}
