using UnityEngine;

// Acao da ENFERMEIRA: ir ao cubiculo tratar o paciente
public class TreatPatient : GAction
{
    public override bool PrePerform()
    {
        // Procura no inventario da enfermeira o cubiculo reservado
        target = inventory.FindItemWithTag("Cubicle");

        if (target == null)
            return false;

        return true;
    }

    public override bool PostPerform()
    {
        // Tratamento concluido: o cubiculo volta ao conjunto de recursos do mundo
        GWorld.Instance.AddCubicle(target);
        inventory.RemoveItem(target);
        GWorld.Instance.GetWorld().ModifyState("FreeCubicle", 1);

        // Nova linha: conta os pacientes em tratamento
        GWorld.Instance.GetWorld().ModifyState("TreatingPatient", 1);

        return true;
    }
}
