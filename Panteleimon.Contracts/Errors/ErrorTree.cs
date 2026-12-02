using System.Text.Json;
using System.Text.Json.Serialization;
using Panteleimon.Domain.Errors;

namespace Panteleimon.Contracts.Errors;

public sealed record ApiError(
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("message")] string Message,
    [property: JsonPropertyName("context"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    IReadOnlyDictionary<string, object?>? Context = null);

/// <summary>
/// Error response body. An array on the wire when the node has only its own errors,
/// an object when it has children (own errors under "$"). The root is always an object.
/// </summary>
[JsonConverter(typeof(ErrorTreeJsonConverter))]
public sealed class ErrorTree
{
    public const string SelfKey = "$";

    public List<ApiError> Errors { get; } = [];
    public Dictionary<string, ErrorTree> Children { get; } = [];
    internal bool IsRoot { get; init; }

    public static ErrorTree From(ErrorNode node, bool isRoot = true)
    {
        var tree = new ErrorTree { IsRoot = isRoot };

        foreach (var failure in node.Own)
        {
            var (type, context) = ErrorWire.Describe(failure.Kind);
            tree.Errors.Add(new ApiError(type, failure.Message, context));
        }

        foreach (var (key, child) in node.Children)
            tree.Children[key] = From(child, isRoot: false);

        return tree;
    }
}

internal sealed class ErrorTreeJsonConverter : JsonConverter<ErrorTree>
{
    public override ErrorTree Read(
        ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var tree = new ErrorTree();

        switch (reader.TokenType)
        {
            case JsonTokenType.StartArray:
                tree.Errors.AddRange(JsonSerializer.Deserialize<List<ApiError>>(ref reader, options)!);
                return tree;

            case JsonTokenType.StartObject:
                while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
                {
                    var name = reader.GetString()!;
                    reader.Read();

                    if (name == ErrorTree.SelfKey)
                        tree.Errors.AddRange(
                            JsonSerializer.Deserialize<List<ApiError>>(ref reader, options)!);
                    else
                        tree.Children[name] = Read(ref reader, typeToConvert, options);
                }
                return tree;

            default:
                throw new JsonException("Expected an error array or an error object.");
        }
    }

    public override void Write(
        Utf8JsonWriter writer, ErrorTree tree, JsonSerializerOptions options)
    {
        if (tree.Children.Count == 0 && !tree.IsRoot)
        {
            JsonSerializer.Serialize(writer, tree.Errors, options);
            return;
        }

        writer.WriteStartObject();

        if (tree.Errors.Count > 0)
        {
            writer.WritePropertyName(ErrorTree.SelfKey);
            JsonSerializer.Serialize(writer, tree.Errors, options);
        }

        foreach (var (name, child) in tree.Children)
        {
            writer.WritePropertyName(name);
            Write(writer, child, options);
        }

        writer.WriteEndObject();
    }
}