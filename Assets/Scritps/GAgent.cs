using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class SubGoal
{
    public Dictionary<int, SubGoal> sgoals;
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
    public List<GAction> action = new List<GAction>();
    public Dictionary<SubGoal, int> goals = new Dictionary<SubGoal, int>();

    private GPlanener palnner;
    Queue<GAction> actionQueue;
    public GAction currentAction;
    SubGoal currentGoal;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GAction[] acts = this.gameObject.GetComponents<GAction>();
        foreach (GAction a in acts)
        {
            action.Add(a);
        }
    }

    void LateUpdate()
    {

    }
}

