namespace TASKS.TASK_4;

public class RewardSlot<T>
{
    public RewardSlot(T reward)
    {
        // TODO
    }

    public bool IsClaimed { get; private set; }
    public event Action<T>? OnClaimed;

    public bool Claim()
    {
        // TODO
        throw new NotImplementedException();
    }
}
