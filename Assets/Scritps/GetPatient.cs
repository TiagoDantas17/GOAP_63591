using UnityEngine;

public class GetPatient : GAction
{
    // Cubiculo reservado para este paciente
    public GameObject resource;

    public override bool PrePerform()
    {
        // 1) Reserva um cubiculo livre
        resource = GWorld.Instance.RemoveCubicle();
        if (resource == null)
            return false;

        // 2) Tira o proximo paciente da fila
        target = GWorld.Instance.RemovePatient();
        if (target == null)
        {
            // Ninguem a espera: devolve o cubiculo e cancela
            GWorld.Instance.AddCubicle(resource);
            resource = null;
            return false;
        }

        // Menos um cubiculo livre
        GWorld.Instance.GetWorld().ModifyState("FreeCubicle", -1);
        return true;
    }

    public override bool PostPerform()
    {
        // O paciente saiu da lista de espera
        GWorld.Instance.GetWorld().ModifyState("Waiting", -1);

        // O paciente recebe o mesmo cubiculo (fica no inventario dele)
        if (target != null)
        {
            GAgent patientAgent = target.GetComponent<GAgent>();
            if (patientAgent != null)
                patientAgent.inventory.AddItem(resource);

        }


        return true;

    }

}