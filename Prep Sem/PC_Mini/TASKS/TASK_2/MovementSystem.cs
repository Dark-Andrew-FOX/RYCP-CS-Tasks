namespace TASKS.TASK_2;

public static class MovementSystem
{
    public static void MoveAll(Position[] positions, int offsetX)
    {
        for (int i = 1; i < positions.Length; i++)
        {
            Position position = positions[i];
            position.X += offsetX;
        }
    }
}
