using UnityEngine;

// Acao do PACIENTE: ir para casa depois de tratado
public class GoHome : GAction
{
    public override bool PrePerform()
    {
        return true;
    }

    public override bool PostPerform()
    {
        // Menos um paciente em tratamento
        GWorld.Instance.GetWorld().ModifyState("TreatingPatient", -1);

        return true;
    }
}
