using UnityEngine;

public class GetPatient : GAction
{
    public override bool PrePerform()
    {
        // Tira o proximo paciente da fila
        target = GWorld.Instance.RemovePatient();

        // Se nao ha ninguem, a acao falha e o plano e cancelado
        if (target == null)
            return false;

        // Menos um paciente a espera
        GWorld.Instance.GetWorld().ModifyState("Waiting", -1);

        return true;
    }

    public override bool PostPerform()
    {
        return true;
    }
}
