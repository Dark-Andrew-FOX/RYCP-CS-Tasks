using TASKS.TASK_1;
using TASKS.TASK_2;
using TASKS.TASK_3;
using TASKS.TASK_4;

// Run the project to check your solutions. You may add your own tests here.
Check("1: longest win streak", () =>
    StreakCalculator.LongestWinStreak(new[] { 2, 1, -1, 3, 4, 5, 0 }) == 3 &&
    StreakCalculator.LongestWinStreak(new[] { -2, 0, -1 }) == 0 &&
    StreakCalculator.LongestWinStreak(new[] { 1, 2, 3 }) == 3 &&
    StreakCalculator.LongestWinStreak(new[] { 5, 4, 0, 1 }) == 2 &&
    StreakCalculator.LongestWinStreak(Array.Empty<int>()) == 0);

Check("2: move all positions", () =>
{
    Position[] positions = { new Position(1, 2), new Position(-3, 4) };
    MovementSystem.MoveAll(positions, 5);
    return positions[0].X == 6 && positions[0].Y == 2 &&
           positions[1].X == 2 && positions[1].Y == 4;
});

Check("2: single position and empty array", () =>
{
    Position[] positions = { new Position(8, 3) };
    MovementSystem.MoveAll(positions, -2);
    MovementSystem.MoveAll(Array.Empty<Position>(), 3);
    return positions[0].X == 6 && positions[0].Y == 3;
});

Check("3.1: total danger", () =>
{
    var catalog = new EncounterCatalog(CreateEncounters());
    return catalog.TotalDanger == 15 &&
           new EncounterCatalog(Array.Empty<IEncounter>()).TotalDanger == 0;
});

Check("3.2: interface", () => (object)new EncounterCatalog(CreateEncounters()) is IEncounterCatalog);

Check("3.2: sorted copy", () =>
{
    IEncounter[] original = CreateEncounters();
    var catalog = new EncounterCatalog(original);
    IEncounter[] sorted = catalog.GetSortedByDanger();
    return sorted.Length == 3 && sorted[0].Danger == 2 &&
           sorted[1].Danger == 5 && sorted[2].Danger == 8 &&
           !ReferenceEquals(original, sorted) &&
           !ReferenceEquals(sorted, catalog.GetSortedByDanger()) &&
           original[0].Name == "Golem" && original[1].Name == "Spikes" &&
           original[2].Name == "Goblin";
});

Check("3.3: filter", () =>
{
    IEncounter[] original = CreateEncounters();
    var catalog = new EncounterCatalog(original);
    IEncounter[] found = catalog.FindAll(e => e.Danger >= 5);
    IEncounter[] traps = catalog.FindAll(e => e is Trap);
    return found.Length == 2 && found[0].Name == "Golem" &&
           found[1].Name == "Goblin" && traps.Length == 1 &&
           traps[0].Name == "Spikes" && catalog.FindAll(e => false).Length == 0 &&
           !ReferenceEquals(original, catalog.FindAll(e => true));
});

Check("4: claim reward once", () =>
{
    var slot = new RewardSlot<int>(100);
    int total = 0;
    int calls = 0;
    bool claimedDuringEvent = false;
    slot.OnClaimed += reward =>
    {
        total += reward;
        calls++;
        claimedDuringEvent = slot.IsClaimed;
    };
    return !slot.IsClaimed && slot.Claim() && slot.IsClaimed &&
           !slot.Claim() && calls == 1 && total == 100 && claimedDuringEvent;
});

Check("4: string reward and no subscribers", () =>
{
    var slot = new RewardSlot<string>("Golden Key");
    string? received = null;
    slot.OnClaimed += reward => received = reward;
    var empty = new RewardSlot<string>("Potion");
    return slot.Claim() && received == "Golden Key" &&
           empty.Claim() && !empty.Claim();
});

static IEncounter[] CreateEncounters()
{
    return new IEncounter[]
    {
        new Monster("Golem", 8),
        new Trap("Spikes", 2),
        new Monster("Goblin", 5)
    };
}

static void Check(string name, Func<bool> test)
{
    try
    {
        Console.WriteLine($"{(test() ? "PASS" : "FAIL")} | {name}");
    }
    catch (NotImplementedException)
    {
        Console.WriteLine($"TODO | {name}");
    }
    catch (Exception exception)
    {
        Console.WriteLine($"ERROR | {name}: {exception.Message}");
    }
}
