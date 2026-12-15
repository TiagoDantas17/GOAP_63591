using System.Collections.Generic;
using UnityEngine;

public sealed class GWorld
{
    private static readonly GWorld instance = new GWorld();
    private static WorldStates world;

    // Fila de pacientes a espera (guarda GameObjects)
    private static Queue<GameObject> patients;

    static GWorld()
    {
        world = new WorldStates();
        patients = new Queue<GameObject>();
    }

    private GWorld()
    {
    }

    public void AddPatient(GameObject p)
    {
        patients.Enqueue(p);
    }

    // Devolve null se nao houver ninguem na fila
    public GameObject RemovePatient()
    {
        if (patients.Count == 0)
            return null;

        return patients.Dequeue();
    }

    public static GWorld Instance
    {
        get { return instance; }
    }

    public WorldStates GetWorld()
    {
        return world;
    }
}