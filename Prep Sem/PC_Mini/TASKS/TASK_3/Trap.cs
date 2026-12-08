namespace TASKS.TASK_3;

public class Trap : IEncounter
{
    public string Name { get; }
    public int Danger { get; }

    public Trap(string name, int danger)
    {
        Name = name;
        Danger = danger;
    }
}
