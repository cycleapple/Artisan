using System;
namespace Artisan.GameInterop;

// Selection and start must run together on the framework thread. An empty preparation
// queue alone is not proof that the requested cosmic recipe is selected.
public sealed class CosmicCraftSelectionGate
{
    private readonly ushort expectedRecipe;
    private readonly long deadline;
    private bool finished;
    public CosmicCraftSelectionGate(ushort recipe, long now, int timeoutMs = 15000)
    {
        if (recipe == 0) throw new ArgumentOutOfRangeException(nameof(recipe));
        if (timeoutMs <= 0) throw new ArgumentOutOfRangeException(nameof(timeoutMs));
        expectedRecipe = recipe;
        deadline = now + timeoutMs;
    }
    public bool Tick(long now, bool preparationPending, bool idle, bool visible, ushort selectedRecipe,
        Action ensureSelection, Action start, Action timeout)
    {
        if (finished) return true;
        if (!preparationPending && idle && visible && selectedRecipe == expectedRecipe)
        {
            start();
            finished = true;
            return true;
        }
        if (now >= deadline)
        {
            timeout();
            finished = true;
            return true;
        }
        ensureSelection();
        return false;
    }
}
