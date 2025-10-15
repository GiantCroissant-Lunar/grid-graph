namespace Plate.GridGraph.UI;

/// <summary>
/// Command palette for searching and executing commands by name.
/// Similar to VS Code's command palette (Ctrl+Shift+P).
/// </summary>
public class CommandPalette
{
    private readonly Dictionary<string, CommandDefinition> _commands;

    public CommandPalette()
    {
        _commands = new Dictionary<string, CommandDefinition>(StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Registers a command in the palette.
    /// </summary>
    public void Register(string id, string displayName, string description, Action handler, KeyboardShortcut? shortcut = null)
    {
        _commands[id] = new CommandDefinition
        {
            Id = id,
            DisplayName = displayName,
            Description = description,
            Handler = handler,
            Shortcut = shortcut
        };
    }

    /// <summary>
    /// Unregisters a command.
    /// </summary>
    public void Unregister(string id)
    {
        _commands.Remove(id);
    }

    /// <summary>
    /// Executes a command by ID.
    /// Returns true if command was found and executed.
    /// </summary>
    public bool Execute(string id)
    {
        if (_commands.TryGetValue(id, out var command))
        {
            command.Handler();
            return true;
        }

        return false;
    }

    /// <summary>
    /// Searches for commands matching a query.
    /// Returns commands sorted by relevance.
    /// </summary>
    public List<CommandDefinition> Search(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return _commands.Values.OrderBy(c => c.DisplayName).ToList();
        }

        var results = new List<(CommandDefinition command, int score)>();

        foreach (var command in _commands.Values)
        {
            var score = CalculateRelevance(command, query);
            if (score > 0)
            {
                results.Add((command, score));
            }
        }

        return results
            .OrderByDescending(r => r.score)
            .ThenBy(r => r.command.DisplayName)
            .Select(r => r.command)
            .ToList();
    }

    /// <summary>
    /// Gets all registered commands.
    /// </summary>
    public IReadOnlyCollection<CommandDefinition> GetAllCommands()
    {
        return _commands.Values.OrderBy(c => c.DisplayName).ToList();
    }

    /// <summary>
    /// Calculates relevance score for a command against a search query.
    /// Higher score = more relevant.
    /// </summary>
    private int CalculateRelevance(CommandDefinition command, string query)
    {
        query = query.ToLowerInvariant();
        var displayName = command.DisplayName.ToLowerInvariant();
        var description = command.Description.ToLowerInvariant();
        var id = command.Id.ToLowerInvariant();

        int score = 0;

        // Exact match on ID
        if (id == query)
            score += 1000;

        // Exact match on display name
        if (displayName == query)
            score += 900;

        // Starts with query
        if (displayName.StartsWith(query))
            score += 800;

        // Contains query in display name
        if (displayName.Contains(query))
            score += 500;

        // Contains query in description
        if (description.Contains(query))
            score += 200;

        // Acronym match (e.g., "dn" matches "Delete Node")
        if (MatchesAcronym(displayName, query))
            score += 300;

        return score;
    }

    /// <summary>
    /// Checks if query matches the acronym of the text.
    /// Example: "dn" matches "Delete Node"
    /// </summary>
    private bool MatchesAcronym(string text, string query)
    {
        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var acronym = string.Concat(words.Select(w => w.Length > 0 ? char.ToLowerInvariant(w[0]) : ' '));
        return acronym.Contains(query);
    }
}

/// <summary>
/// Represents a command in the command palette.
/// </summary>
public class CommandDefinition
{
    public required string Id { get; init; }
    public required string DisplayName { get; init; }
    public required string Description { get; init; }
    public required Action Handler { get; init; }
    public KeyboardShortcut? Shortcut { get; init; }

    public override string ToString()
    {
        if (Shortcut != null)
        {
            return $"{DisplayName} ({Shortcut})";
        }
        return DisplayName;
    }
}
