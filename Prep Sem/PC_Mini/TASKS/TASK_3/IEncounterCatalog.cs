namespace TASKS.TASK_3;

public interface IEncounterCatalog
{
    int TotalDanger { get; }
    IEncounter[] GetSortedByDanger();
}
