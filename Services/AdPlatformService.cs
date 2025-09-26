using AdPlatformService.Models;
using System.Collections.Concurrent;

namespace AdPlatformService.Services;

public class AdPlatformService
{
    // Потокобезопасный словарь для быстрого поиска площадок по локации
    private readonly ConcurrentDictionary<string, HashSet<string>> _locationIndex = new();

    public void LoadData(IEnumerable<AdPlatform> platforms)
    {
        _locationIndex.Clear();

        foreach (var platform in platforms)
        {
            foreach (var location in platform.Locations)
            {
                var normalizedLocation = NormalizeLocation(location);

                _locationIndex.AddOrUpdate(normalizedLocation,
                key => new HashSet<string> { platform.Name },
                (key, existingSet) =>
                {
                    existingSet.Add(platform.Name);
                    return existingSet;
                });
            }
        }
    }

    public IEnumerable<string> FindPlatforms(string location)
    {
        var normalizedLocation = NormalizeLocation(location);
        var result = new HashSet<string>();

        foreach (var indexedLocation in _locationIndex.Keys)
        {
            if (normalizedLocation.StartsWith(indexedLocation))
            {
                if (_locationIndex.TryGetValue(indexedLocation, out var platforms))
                {
                    result.UnionWith(platforms);
                }
            }
        }
        return result;
    }

    private static string NormalizeLocation(string location)
    {
        return location.Trim().Trim('/').ToLowerInvariant();
    }

}