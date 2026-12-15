using UnityEngine;

public class GoToWaitingRoom : GAction
{
    public override bool PrePerform()
    {
        return true;
    }

    public override bool PostPerform()
    {
        // O paciente "lembra-se" que ja esta na sala de espera.
        // Se tiver de replanear, nao volta ao inicio.
        beliefs.ModifyState("isWaiting", 1);

        // Avisa o mundo que ha mais um paciente a espera
        GWorld.Instance.GetWorld().ModifyState("Waiting", 1);

        // Mete este paciente na fila para a enfermeira o encontrar
        GWorld.Instance.AddPatient(this.gameObject);

        return true;
    }
}