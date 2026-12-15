using UnityEngine;

public class PatientSpawner : MonoBehaviour
{
    public GameObject patientPrefab;
    public int numPatients = 10;
    public float interval = 2f;

    void Start()
    {
        for (int i = 0; i < numPatients; i++)
            Invoke(nameof(Spawn), i * interval);
    }

    void Spawn()
    {
        Instantiate(patientPrefab, transform.position, Quaternion.identity);
    }
}
