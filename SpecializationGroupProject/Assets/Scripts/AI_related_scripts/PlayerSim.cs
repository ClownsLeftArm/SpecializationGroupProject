using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Collections;

public class PlayerSim : MonoBehaviour
{

    private enum State
    {
        Idle,
        Roam,
        MovingToAction,
        PerformingAction
    }

    private enum GlobalState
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
    private List<SmartObject> smartObjects = new();
    private Dictionary<NeedType, float> needs = new Dictionary<NeedType, float>();
    private State currentState;
    private GlobalState currentGlobalState;
    private Vector3 currentDestination;
    private NeedsChoice currentChoice;
    private float timeInState = 0f;
    private float pickIntervallCounter = 0f;

    public float minAcceptableScore = 5f;
    public float needEmergencyThreshold = 15f;
    public float patrolRadius = 20f;
    public float minDistanceUntilReached = 10f;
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
        GetSmartObjects();
        EnterState(State.Roam);
        GetNewRandomPosition();
        Pick();
    }

    void Update()
    {
        timeInState += Time.deltaTime;
        pickIntervallCounter += Time.deltaTime;
        Debug.Log($"action: {currentState}");

        switch (currentGlobalState)
        {
            case GlobalState.HomeState:
                
                NeedsDecay();
                break;
            case GlobalState.DungeonState:

                break;
        }

        switch (currentState)
        {
            case State.Idle:

                break;
            
            case State.Roam:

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

                if(done || interrupt)
                {
                    Pick();
                }
                break;
        }
    }

    private void Pick()
    {
        Debug.Log("pick");
        pickIntervallCounter = 0;

        NeedsChoice? next = Choose();

        if(next.HasValue && next.Value.obj == currentChoice.obj && next.Value.action == currentChoice.action)
        {
            if (currentState == State.PerformingAction && timeInState >= currentChoice.action.actionLength)
            {
                timeInState = 0f;
                return;
            }
            
        }

        Release();

        if(next == null)
        {
            //EnterState(State.Idle);
            EnterState(State.Roam);
            return;
        }

        currentChoice = next.Value;

        MoveTo(currentChoice.obj.InteractionPoint.position, State.MovingToAction);

    }

    private NeedsChoice? Choose()
    {
        NeedsChoice? best = null;

        float bestScore = minAcceptableScore;

        foreach(SmartObject obj in smartObjects)
        {
            float dist = Vector3.Distance(transform.position, obj.InteractionPoint.position);
            foreach(ActionData action in obj.actions)
            {
                float score = ScoreAction(action) / (1f + dist);
                Debug.Log($"bestScore: {score}");

                if(score > bestScore)
                {
                    bestScore = score;
                    best = new NeedsChoice {obj = obj, action = action, score = score};
                }
            }
        }
        
        return best;
    }

    private void Release()
    {
        currentChoice = default;
    }

    private float ScoreAction(ActionData action)
    {
        float score = 0;
        foreach(Advertisement ad in action.ads)
        {
            float value = needs[ad.need];
            float gain = ad.gain > 0 ? Mathf.Min(ad.gain, 100f - value) : ad.gain;

            score += value < needEmergencyThreshold ? float.MaxValue : ad.need.Urgency(value) * gain;
        }
        return score;
    }

    private void EnterState(State state)
    {
        timeInState = 0;
        currentState = state;
    }

    private bool Interrupt()
    {
        foreach (var n in needs)
        {
            if (n.Value < needEmergencyThreshold && currentChoice.action == null || Array.TrueForAll(currentChoice.action.ads, a => a.need != n.Key))
            {
                return true;
            }
        }
        return false;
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
            needs[ad.need] = Mathf.Clamp(needs[ad.need] + Time.deltaTime * ad.gain /* / action.actionLength * timeInState*/, 0, 100);
        }
    }

    private bool Arrived()
    {
        if (agent.pathPending) return false;

        if (agent.remainingDistance < minDistanceUntilReached) return true;

        return false;
    }

    private void MoveTo(Vector3 pos, State state)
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


    private void GetSmartObjects()
    {
        smartObjects.Clear();
        smartObjects.AddRange(FindObjectsByType<SmartObject>().ToList());
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(/*transform.position*/new Vector3(0,0,0), patrolRadius);
        Gizmos.DrawSphere(currentDestination, 1f);
        
    }

    private void OnGUI()
    {
        int offsetIndex = 0;

        GUI.Label(new Rect(10, 10, 1000, 100), $"State: {currentState}");

        int startPos = 100;
        foreach (NeedType n in needTypes)
        {
            offsetIndex++;
            GUI.Label(new Rect(10, startPos + 20 * offsetIndex, 1000, 100), $"{n.name}: {needs[n]}");
        }
    }

}
