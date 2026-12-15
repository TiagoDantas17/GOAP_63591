using UnityEngine;

// Acao do PACIENTE: ir ao cubiculo que a enfermeira lhe atribuiu
public class GetTreated : GAction
{
    public override bool PrePerform()
    {
        // Procura no inventario do paciente um objeto com a Tag "Cubicle"
        target = inventory.FindItemWithTag("Cubicle");

        // Ainda nao tem cubiculo: a acao falha e o paciente continua a espera
        if (target == null)
            return false;

        return true;
    }

    public override bool PostPerform()
    {
        // O paciente ja foi tratado (a acao GoHome precisa deste estado)
        beliefs.ModifyState("isTreated", 1);

        // O cubiculo e devolvido ao mundo pela enfermeira (so uma vez!),
        // por isso aqui so o tiramos do inventario do paciente
        inventory.RemoveItem(target);

        return true;
    }
}
