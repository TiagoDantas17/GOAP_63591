public class Nurse : GAgent
{
    protected override void Start()
    {
        base.Start();

        // remove = false: a enfermeira repete este objetivo sempre que houver pacientes
        SubGoal s1 = new SubGoal("treatPatient", 1, false);
        goals.Add(s1, 3);
    }
}
