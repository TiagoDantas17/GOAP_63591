using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class SubGoal
{
    public Dictionary<string, int> sgoals;
    public bool remove;

    public SubGoal(string s, int i, bool r)
    {
        sgoals = new Dictionary<string, int>();
        sgoals.Add(s, i);
        remove = r;
    }
}

public class GAgent : MonoBehaviour
{
    public List<GAction> actions = new List<GAction>();
    public Dictionary<SubGoal, int> goals = new Dictionary<SubGoal, int>();
    public GInventory inventory = new GInventory();
    public WorldStates beliefs = new WorldStates();

    GPlanner planner;
    Queue<GAction> actionQueue;
    public GAction currentAction;
    SubGoal currentGoal;
    bool invoked = false;

    protected virtual void Start()
    {
        GAction[] acts = this.GetComponents<GAction>();
        foreach (GAction a in acts)
        {
            // Todas as acoes partilham o inventario e as crencas deste agente
            a.inventory = inventory;
            a.beliefs = beliefs;
            actions.Add(a);
        }
    }

    void CompleteAction()
    {
        currentAction.running = false;
        currentAction.PostPerform();
        invoked = false;
    }

    void LateUpdate()
    {
        // 1) Se ha uma acao a decorrer, espera que o agente chegue ao destino
        if (currentAction != null && currentAction.running)
        {
            if (!currentAction.agent.pathPending && currentAction.agent.remainingDistance < 1f)
            {
                if (!invoked)
                {
                    Invoke("CompleteAction", currentAction.duration);
                    invoked = true;
                }
            }
            return;
        }

        // 2) Se nao ha plano, cria um (usando tambem as crencas do agente)
        if (planner == null || actionQueue == null)
        {
            planner = new GPlanner();

            var sortedGoals = from entry in goals orderby entry.Value descending select entry;

            foreach (KeyValuePair<SubGoal, int> sg in sortedGoals)
            {
                actionQueue = planner.Plan(actions, sg.Key.sgoals, beliefs);
                if (actionQueue != null)
                {
                    currentGoal = sg.Key;
                    break;
                }
            }
        }

        // 3) Plano terminado
        if (actionQueue != null && actionQueue.Count == 0)
        {
            if (currentGoal.remove)
                goals.Remove(currentGoal);

            planner = null;
        }

        // 4) Executa a proxima acao do plano
        if (actionQueue != null && actionQueue.Count > 0)
        {
            currentAction = actionQueue.Dequeue();

            if (currentAction.PrePerform())
            {
                // Se nao ha target, escolhe um ao acaso entre os objetos com a Tag
                if (currentAction.target == null && !string.IsNullOrEmpty(currentAction.targetTag))
                {
                    GameObject[] options = GameObject.FindGameObjectsWithTag(currentAction.targetTag);
                    if (options.Length > 0)
                        currentAction.target = options[Random.Range(0, options.Length)];
                }

                if (currentAction.target != null)
                {
                    Vector3 dest = currentAction.target.transform.position;

                    // Pequeno desvio aleatorio (so para destinos por Tag),
                    // para os agentes nao ficarem todos no mesmo ponto
                    if (!string.IsNullOrEmpty(currentAction.targetTag))
                    {
                        Vector3 offset = Random.insideUnitSphere * 1.5f;
                        offset.y = 0;

                        NavMeshHit hit;
                        if (NavMesh.SamplePosition(dest + offset, out hit, 2f, NavMesh.AllAreas))
                            dest = hit.position;
                    }

                    currentAction.running = true;
                    currentAction.agent.SetDestination(dest);
                }
                else
                {
                    Debug.LogWarning("A acao " + currentAction.actionName +
                        " nao tem Target nem Target Tag valida!");
                    actionQueue = null;
                }
            }
            else
            {
                // PrePerform falhou: cancela o plano e volta a planear no proximo frame
                actionQueue = null;
            }
        }
    }
}
