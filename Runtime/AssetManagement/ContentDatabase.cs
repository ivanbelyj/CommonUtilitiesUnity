using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Immutable content lookup built from an already loaded asset set.
/// </summary>
/// <remarks>
/// Construction validates content integrity and fails fast.
/// </remarks>
public sealed class ContentDatabase<T> : IContentDatabase<T> where T : UnityEngine.Object
{
    private readonly Dictionary<string, T> assetsById;
    private readonly T[] sortedAssets;

    /// <param name="idSelector">
    /// Extracts the stable content id.
    /// </param>
    public ContentDatabase(IEnumerable<T> assets, Func<T, string> idSelector)
    {
        if (assets == null) throw new ArgumentNullException(nameof(assets));
        if (idSelector == null) throw new ArgumentNullException(nameof(idSelector));

        assetsById = new Dictionary<string, T>(StringComparer.Ordinal);

        foreach (T asset in assets)
        {
            if (asset == null)
                throw new InvalidOperationException($"{TypeName}: content set contains a null asset");

            string id = idSelector(asset);
            if (string.IsNullOrEmpty(id))
                throw new InvalidOperationException($"{TypeName}: empty content id on '{asset.name}'");

            if (!assetsById.TryAdd(id, asset))
                throw new InvalidOperationException(
                    $"{TypeName}: duplicate content id '{id}' " +
                    $"('{assetsById[id].name}' and '{asset.name}')");
        }

        // Ordinal ordering keeps enumeration identical across machines and cultures
        sortedAssets = assetsById
            .OrderBy(pair => pair.Key, StringComparer.Ordinal)
            .Select(pair => pair.Value)
            .ToArray();
    }

    public IReadOnlyList<T> All => sortedAssets;

    public int Count => assetsById.Count;

    public T Get(string id)
    {
        if (assetsById.TryGetValue(id, out T asset)) return asset;
        throw new KeyNotFoundException(
            $"{TypeName}: content id '{id}' not found ({Count} entries loaded)");
    }

    public bool TryGet(string id, out T asset) => assetsById.TryGetValue(id, out asset);

    public bool Contains(string id) => assetsById.ContainsKey(id);

    private static string TypeName => typeof(T).Name;
}