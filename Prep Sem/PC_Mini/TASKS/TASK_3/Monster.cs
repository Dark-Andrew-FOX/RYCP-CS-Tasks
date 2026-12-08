namespace TASKS.TASK_3;

public class Monster : IEncounter
{
    public string Name { get; }
    public int Danger { get; }

    public Monster(string name, int danger)
    {
        Name = name;
        Danger = danger;
    }
}
