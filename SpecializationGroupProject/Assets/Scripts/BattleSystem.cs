using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum BattleState
{
    Start,
    PlayerTurn,
    EnemyTurn,
    Won,
    Lost,
    OutOfCombat
}

public class BattleSystem : MonoBehaviour
{
    public BattleState state;

    public GameObject player;
    public GameObject enemy;

    public GameObject outputBox;
    public GameObject textObject;

    Player playerUnit;
    Enemy enemyUnit;

    [SerializeField]
    List<Message> messageList = new List<Message>();

    void Start()
    {
        state = BattleState.OutOfCombat;
    }

    public void StartBattle()
    {
        SendMessageToLog("You have entered the dungeon!", Color.lightBlue);

        playerUnit = player.GetComponent<Player>();
        enemyUnit = enemy.GetComponent<Enemy>();

        state = BattleState.PlayerTurn;
        PlayerTurn();
    }

    void PlayerTurn()
    {
        StartCoroutine(PlayerAttack());
    }

    IEnumerator PlayerAttack()
    {
        SendMessageToLog("The player attacks the enemy!", Color.lightBlue);

        yield return new WaitForSeconds(0.5f);

        bool isDead = enemyUnit.TakeDamage(playerUnit.Damage);
        SendMessageToLog("The Player did " + playerUnit.Damage + " DMG!", Color.green);

        yield return new WaitForSeconds(2f);

        if (isDead)
        {
            state = BattleState.Won;
            EndBattle();
        }
        else
        {
            state = BattleState.EnemyTurn;
            EnemyTurn();
        }
    }

    void EnemyTurn()
    {
        StartCoroutine(EnemyAttack());
    }

    IEnumerator EnemyAttack()
    {
        SendMessageToLog("The enemy attacks the player!", Color.lightBlue);

        yield return new WaitForSeconds(0.5f);

        bool isDead = playerUnit.TakeDamage(enemyUnit.Damage);
        SendMessageToLog("The Player took " + enemyUnit.Damage + " DMG!", Color.red);
        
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

    void EndBattle()
    {
        if (state == BattleState.Won)
        {
            SendMessageToLog("You won the battle!", Color.lightGreen);
        }
        else if (state == BattleState.Lost)
        {
            SendMessageToLog("You lost the battle ;(", Color.darkRed);
        }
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
