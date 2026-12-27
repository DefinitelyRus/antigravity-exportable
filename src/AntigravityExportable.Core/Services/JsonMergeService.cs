using System.Text.Json;
using System.Text.Json.Nodes;

namespace AntigravityExportable.Core.Services;

/// <summary>
/// Deep-merges JSON configuration files while preserving target-specific keys.
/// </summary>
public static class JsonMergeService
{
    #region Public Methods

    /// <summary>
    /// Deep-merges <paramref name="incomingJson"/> into
    /// <paramref name="existingJson"/>.
    /// </summary>
    /// <param name="existingJson">The target JSON content.</param>
    /// <param name="incomingJson">The source JSON content.</param>
    /// <returns>The merged, indented JSON string.</returns>
    public static string DeepMerge(string existingJson, string incomingJson)
    {
        JsonNode? targetNode = JsonNode.Parse(existingJson);
        JsonNode? sourceNode = JsonNode.Parse(incomingJson);

        if (targetNode is not JsonObject targetObj
            || sourceNode is not JsonObject sourceObj)
        {
            return incomingJson;
        }

        MergeObjects(targetObj, sourceObj);

        JsonSerializerOptions options = new() { WriteIndented = true };
        return targetObj.ToJsonString(options);
    }

    #endregion

    #region Private Methods

    private static void MergeObjects(JsonObject target, JsonObject source)
    {
        foreach (KeyValuePair<string, JsonNode?> kvp in source)
        {
            if (kvp.Value is JsonObject sourceChild
                && target[kvp.Key] is JsonObject targetChild)
            {
                MergeObjects(targetChild, sourceChild);
            }
            else
            {
                target[kvp.Key] = kvp.Value?.DeepClone();
            }
        }
    }

    #endregion
}
