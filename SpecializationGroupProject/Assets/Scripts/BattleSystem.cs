
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
    private PlayerSim playerSimRef;
    public GameObject player;
    [SerializeField]
    float textCooldown;

    [Header("Different Tiered Enemies")]
    [Space]
    [SerializeField]
    List<Enemy> tier1Enemies = new List<Enemy>();
    [SerializeField]
    List<Enemy> tier2Enemies = new List<Enemy>();
    [SerializeField]
    List<Enemy> tier3Enemies = new List<Enemy>();

    List<Enemy> copyTier1Enemies = new();
    List<Enemy> copyTier2Enemies = new();
    List<Enemy> copyTier3Enemies = new();
    List<Enemy> defeatedEnemies = new List<Enemy>();

    [Header("UI References")]
    [Space]
    public GameObject outputContentBox;
    public GameObject textObject;
    public GameObject dungeonButton;
    public Button tier2Button;
    public Button tier3Button;
    [SerializeField] private GameObject outputLog;
    [SerializeField] private GameObject victoryPanel;

    Player playerUnit;
    Enemy enemyUnit;
    int lootedGold;

    [Space]
    [SerializeField]
    List<Message> messageList = new List<Message>();

    void Start()
    {
        playerSimRef = FindAnyObjectByType<PlayerSim>();
        state = BattleState.OutOfCombat;
        copyTier1Enemies.AddRange(tier1Enemies);
        copyTier2Enemies.AddRange(tier2Enemies);
        copyTier3Enemies.AddRange(tier3Enemies);
    }

    private void StartBattle(DungeonTier tier)
    {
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
        dungeonTier = chosenTier.dungeonTier;
        SendMessageToLog("You have entered the " + dungeonTier + " dungeon!", Color.darkRed);
        outputLog.gameObject.SetActive(true);
        StartBattle(dungeonTier);
    }

    private void PlayerTurn()
    {
        StartCoroutine(PlayerAttack());
    }

    private IEnumerator PlayerAttack()
    {
        yield return new WaitForSeconds(textCooldown);

        SendMessageToLog("The Player attacks " + enemyUnit.enemyName + "!", Color.lightBlue);

        yield return new WaitForSeconds(textCooldown);

        int physicalDamage = UnityEngine.Random.Range(playerUnit.minPhysicalDamage, playerUnit.maxPhysicalDamage);
        int magicalDamage = UnityEngine.Random.Range(playerUnit.minPhysicalDamage, playerUnit.maxPhysicalDamage);
        bool isDead = enemyUnit.TakeDamage(physicalDamage, magicalDamage);
        SendMessageToLog("The Player did " + enemyUnit.dealtPhysicalDamage + " physical damage and " + enemyUnit.dealtMagicalDamage + " magical damage!", Color.green);
        Debug.Log(enemyUnit.enemyName + ": " + enemyUnit.CurrentHealth + "/" + enemyUnit.MaxHealth);

        yield return new WaitForSeconds(textCooldown);

        if (isDead)
        {
            SendMessageToLog("The Player has defeated " + enemyUnit.enemyName, Color.orange);
            EnemyDied();

            if (tier1Enemies.Count <= 0 || tier2Enemies.Count <= 0 || tier3Enemies.Count <= 0)
            {
                state = BattleState.Won;
                StartCoroutine(EndBattle());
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

        yield return new WaitForSeconds(textCooldown);

        int enemyPhysicalDamage = UnityEngine.Random.Range(enemyUnit.GetMinPhysicalDamage, enemyUnit.GetMaxPhysicalDamage);
        int enemyMagicalDamage = UnityEngine.Random.Range(enemyUnit.GetMinMagicalDamage, enemyUnit.GetMaxMagicalDamage);
        bool isDead = playerUnit.TakeDamage(enemyPhysicalDamage, enemyMagicalDamage);
        SendMessageToLog(enemyUnit.enemyName + " did " + playerUnit.dealtPhysicalDamage + " physical damage and " + playerUnit.dealtMagicalDamage + " magical damage!", Color.red);
        Debug.Log("Player: " + playerUnit.CurrentHealth + "/" + playerUnit.maxHealth);

        if (isDead)
        {
            state = BattleState.Lost;
            StartCoroutine(EndBattle());
        }
        else
        {
            state = BattleState.PlayerTurn;
            PlayerTurn();
        }
    }

    private void EnemyDied()
    {
        switch (dungeonTier)
        {
            case DungeonTier.Tier1:
                int tier1Gold = UnityEngine.Random.Range(tier1Enemies[0].GetMinGold, tier1Enemies[0].GetMaxGold);
                lootedGold += tier1Gold;
                defeatedEnemies.Add(tier1Enemies[0]);
                tier1Enemies.RemoveAt(0);
                break;

            case DungeonTier.Tier2:
                int tier2Gold = UnityEngine.Random.Range(tier2Enemies[0].GetMinGold, tier2Enemies[0].GetMaxGold);
                lootedGold += tier2Gold;
                defeatedEnemies.Add(tier2Enemies[0]);
                tier2Enemies.RemoveAt(0);
                break;

            case DungeonTier.Tier3:
                int tier3Gold = UnityEngine.Random.Range(tier3Enemies[0].GetMinGold, tier3Enemies[0].GetMaxGold);
                lootedGold += tier3Gold;
                defeatedEnemies.Add(tier3Enemies[0]);
                tier3Enemies.RemoveAt(0);
                break;
        }
    }

    private IEnumerator EndBattle()
    {
        if (state == BattleState.Won)
        {
            yield return new WaitForSeconds(textCooldown);

            SendMessageToLog("You won the battle!", Color.lightGreen);
            ResetDungeonEnemyList();

            if (dungeonTier == DungeonTier.Tier1) tier2Button.interactable = true;
            if (dungeonTier == DungeonTier.Tier2) tier3Button.interactable = true;

            yield return new WaitForSeconds(textCooldown);
            Debug.Log("The Player has conquered the dungeon!");
        }
        else if (state == BattleState.Lost)
        {
            yield return new WaitForSeconds(textCooldown);

            SendMessageToLog("You lost the battle!", Color.red);
            ClearEnemyList();

            yield return new WaitForSeconds(textCooldown);
            Debug.Log("The Player has died!");
        }
        playerSimRef.gameObject.SetActive(true);
        playerSimRef.currentGlobalState = PlayerSim.GlobalState.HomeState;
        playerSimRef.MoveTo(new Vector3(0, 0, 0) , PlayerSim.State.Roam);

        SendMessageToLog("You collected " + lootedGold + " gold coins!", Color.yellow);
        Inventory.gold += lootedGold;
        lootedGold = 0;
        playerUnit.SetHealth();

        dungeonButton.SetActive(true);

        if (state == BattleState.Won && dungeonTier == DungeonTier.Tier3)
        {
            PlayerWon();
        }

        foreach(NeedType n in playerSimRef.needTypes)
        {
            playerSimRef.needs[n] -= playerSimRef.needs[n] * .5f;
        }
    }

    private void ResetDungeonEnemyList()
    {
        foreach (Enemy enemy in defeatedEnemies)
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

    private void ClearEnemyList()
    {
        switch (dungeonTier)
        {
            case DungeonTier.Tier1:
                tier1Enemies.Clear();
                tier1Enemies.AddRange(copyTier1Enemies);
                break;

            case DungeonTier.Tier2:
                tier2Enemies.Clear();
                tier2Enemies.AddRange(copyTier2Enemies);
                break;

            case DungeonTier.Tier3:
                tier3Enemies.Clear();
                tier3Enemies.AddRange(copyTier3Enemies);
                break;
        }
    }

    private void PlayerWon()
    {
        victoryPanel.SetActive(true);
    }

    public void SendMessageToLog(string textToSend, Color color)
    {
        Message newMessage = new Message();

        newMessage.text = textToSend;
        GameObject newText = Instantiate(textObject, outputContentBox.transform);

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
