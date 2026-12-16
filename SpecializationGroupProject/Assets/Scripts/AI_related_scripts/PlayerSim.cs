using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.AI;

public class PlayerSim : MonoBehaviour
{

    public enum State
    {
        Idle,
        Roam,
        MovingToAction,
        PerformingAction
    }

    public enum GlobalState
    {
        HomeState,
        DungeonState
    }

    public struct NeedsChoice
    {
        public SmartObject obj;
        public ActionData action;
        public float score;
    }

    private NavMeshAgent agent;
    private State currentState;
    public GlobalState currentGlobalState;
    private Vector3 currentDestination;
    private NeedsChoice currentChoice;
    private float timeInState = 0f;
    private float pickIntervallCounter = 0f;
    private float distanceFallof = 1;
    private MainMenu mainMenuRef;
    [SerializeField]
    private GameObject LogContentBox;
    [SerializeField]
    private GameObject textObject;
    private Stack<Message> MessageStack = new();


    public List<SmartObject> smartObjects = new();
    public float minAcceptableScore = 5f;
    public float needEmergencyThreshold = 15f;
    public float patrolRadius = 20f;
    public float minDistanceUntilReached = 10f;
    public float fontSize = 12f;
    [NonSerialized]
    public Dictionary<NeedType, float> needs = new Dictionary<NeedType, float>();
    public NeedType[] needTypes;

    private void Awake()
    {
        foreach(NeedType n in needTypes)
        {
            needs[n] = n.startValue;
        }
    }

    void Start()
    {
        currentGlobalState = GlobalState.HomeState;
        agent = GetComponent<NavMeshAgent>();
        mainMenuRef = FindAnyObjectByType<MainMenu>();
        GetSmartObjects();
        EnterState(State.Roam);
        GetNewRandomPosition();
        Pick();
    }

    void Update()
    {
        timeInState += Time.deltaTime;
        //Debug.Log($"action: {currentState}");

        switch (currentGlobalState)
        {
            case GlobalState.HomeState:
                this.gameObject.SetActive(true);
                NeedsDecay();
                break;
            case GlobalState.DungeonState:
                if (Arrived())
                {
                    mainMenuRef.OpenDungeonSelectMenu();
                    this.gameObject.SetActive(false);
                    Debug.Log("Dungeon Select");
                }
                break;
        }

        if (currentGlobalState == GlobalState.DungeonState) return;

        switch (currentState)
        {
            case State.Idle:

                break;
            
            case State.Roam:
                pickIntervallCounter += Time.deltaTime;

                if (pickIntervallCounter >= 5) Pick();
                if (agent.remainingDistance < minDistanceUntilReached)
                {
                    GetNewRandomPosition();
                }
                break;
            
            case State.MovingToAction:

                if (Arrived())
                {
                    EnterState(State.PerformingAction);
                    break;   
                }
                
                break;
            
            case State.PerformingAction:
                
                NeedsGain(currentChoice.action, currentChoice.action.actionLength);
                bool done = timeInState >= currentChoice.action.actionLength;
                bool interrupt = timeInState >= 10f && Interrupt();

                // is it interuppting to early??
                if (done || interrupt)
                {
                    //EnterState(State.Roam);
                    Pick();
                }
                
                break;
        }
    }

    private void Pick()
    {
        //Debug.Log("pick");
        pickIntervallCounter = 0;

        NeedsChoice? next = Choose();

        // check if the player needs to use the same obj as the current
        if (next.HasValue && next.Value.obj == currentChoice.obj && next.Value.action == currentChoice.action)
        {   
            // is the player ready to perform the same action again?
            if (currentState == State.PerformingAction && timeInState >= currentChoice.action.actionLength)
            {
                timeInState = 0f;
                return;
            }

        }
        
        Release();

        // roam if the player is all fine
        if (next == null)
        {
            EnterState(State.Roam);
            Debug.LogError("null --> needs Satisfied");
        }
        else
        {
            currentChoice = next.Value;
            // move to the selected obj to gain some needs back  
            MoveTo(currentChoice.obj.InteractionPoint.position, State.MovingToAction);
            
        }

        string msg = $"Sim Chose to roam -> All needs are satisfied";
        if (currentChoice.action)
        {
            switch (currentChoice.action.displayName)
            {
                case "Eat":
                    msg = $"Sim Chose to Eat -> Because hungry";
                    break;
                case "Drink":
                    msg = $"Sim Chose to Drink -> Because thirsty";
                    break;
                case "Sleep":
                    msg = $"Sim Chose to Sleep -> Because Low energy";
                    break;
               
            }
        }
        Color color = Color.white;
        SendMessageToLog(msg, color);

    }

    private NeedsChoice? Choose()
    {
        NeedsChoice? best = null;

        float bestScore = minAcceptableScore;

        foreach (SmartObject obj in smartObjects)
        {
            float dist = Vector3.Distance(transform.position, obj.InteractionPoint.position);
            foreach (ActionData action in obj.actions)
            {
                float score = (ScoreAction(action) - (1f + dist * distanceFallof)) / 100f; //dividing with 100 to avoid having so large values
                //Debug.Log($"ScoreCalc: ({action.displayName}) {ScoreAction(action)} - (1f + {dist} * {distanceFallof}) / 100 = Score: {score}");

                if (score > bestScore)
                {
                    bestScore = score;
                    best = new NeedsChoice { obj = obj, action = action, score = score };
                }
            }
        }

        return best;
    }


    private float ScoreAction(ActionData action)
    {
        float score = 0;
        foreach (Advertisement ad in action.ads)
        {
            float value = needs[ad.need];
            float gain = ad.gain /*  > 0 ? Mathf.Min(ad.gain, 100f - value) : ad.gain*/;

            score += value < needEmergencyThreshold ? float.MaxValue : ad.need.Urgency(value) * gain;
        }
        return score;
    }


    private bool Interrupt()
    {
        foreach (var n in needs)
        {
            if (n.Value < needEmergencyThreshold && currentChoice.action == null || Array.TrueForAll(currentChoice.action.ads, a => a.need != n.Key))
            {
                //Debug.LogError("Interupted action");
                return true;
            }
        }
        return false;
    }
    private void Release()
    {
        currentChoice = default;
    }

    private void EnterState(State state)
    {
        timeInState = 0;
        currentState = state;
    }

    private void NeedsDecay()
    {
        foreach(NeedType n in needTypes)
        {
            needs[n] = Mathf.Clamp(needs[n] -= Time.deltaTime * n.DecayAmount, 0, 100);
        }
    }
  
    private void NeedsGain(ActionData action, float ActionTime)
    {
        foreach(Advertisement ad in action.ads)
        {
            // calculates how much to gain so the time the actyion take and the amount the action should give is correct. ex: actionTime = 10, gain = 30, --> should get deltatime * 3 to get 30 gain in 10 sec 
            float adGain = ad.gain / ActionTime;
            needs[ad.need] = Mathf.Clamp(needs[ad.need] + Time.deltaTime * adGain/* * ad.gain*/ /* / action.actionLength * timeInState*/, 0, 100);
        }
        
    }

    private bool Arrived()
    {
        if (agent.pathPending) return false;

        if (agent.remainingDistance < minDistanceUntilReached) return true;

        return false;
    }

    public void MoveTo(Vector3 pos, State state)
    {
        EnterState(state);
        currentDestination = pos;
        agent.SetDestination(currentDestination);
    }

    private void GetNewRandomPosition()
    {
        Vector3 randomPos = UnityEngine.Random.insideUnitSphere * patrolRadius/* + transform.position*/;
        NavMeshHit hit;
        NavMesh.SamplePosition(randomPos, out hit, patrolRadius, 1);
        MoveTo(hit.position, State.Roam);
    }


    public void GetSmartObjects()
    {
        smartObjects.Clear();
        //smartObjects.AddRange(FindObjectsByType<SmartObject>().ToList());
        List<SmartObject> objects = FindObjectsByType<SmartObject>().ToList();
        foreach(SmartObject obj in objects)
        {
            if (!obj.isPlaced) continue;
            smartObjects.Add(obj);  
        }
    }
    public void SendMessageToLog(string textToSend, Color color)
    {
        Message newMessage = new Message();

        newMessage.text = textToSend;
        GameObject newText = Instantiate(textObject, LogContentBox.transform);

        newMessage.textMessageObject = newText.GetComponent<TMP_Text>();
        newMessage.textMessageObject.text = newMessage.text;
        newMessage.textMessageObject.color = color;
        //newMessage.textMessageObject.fontSize = fontSize; 

        MessageStack.Push(newMessage);
        //messageList.Add(newMessage);
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(new Vector3(0,0,0), patrolRadius);
        Gizmos.DrawSphere(currentDestination, 1f);
        
    }

    //private void OnGUI()
    //{
    //    int offsetIndex = 0;

    //    GUI.Label(new Rect(10, 10, 1000, 100), $"State: {currentState}");

    //    int startPos = 100;
    //    foreach (NeedType n in needTypes)
    //    {
    //        offsetIndex++;
    //        GUI.Label(new Rect(10, startPos + 20 * offsetIndex, 1000, 100), $"{n.name}: {needs[n]}");
    //    }
    //}

}
