using System.Collections.Generic;

/// <summary>
/// Read-only lookup of game content by its stable identifier.
/// </summary>
/// <remarks>
/// Keys are content ids referenced by save files, network messages and generation declarations.
/// They must remain stable across asset renames, content rebuilds and load order changes.
/// Implementations own neither asset loading nor asset lifetime.
/// </remarks>
/// <typeparam name="T">Content asset type.</typeparam>
public interface IContentDatabase<T> where T : UnityEngine.Object
{
    /// <summary>All entries ordered by id. Enumeration order is deterministic.</summary>
    IReadOnlyList<T> All { get; }

    /// <summary>Number of entries in the database.</summary>
    int Count { get; }

    /// <summary>Returns the entry with the given id.</summary>
    /// <exception cref="KeyNotFoundException">No entry with <paramref name="id"/> exists.</exception>
    T Get(string id);

    bool TryGet(string id, out T asset);

    bool Contains(string id);
}