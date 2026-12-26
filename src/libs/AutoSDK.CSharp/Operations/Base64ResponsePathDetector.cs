using AutoSDK.Extensions;
using Microsoft.OpenApi;

namespace AutoSDK.Generation;

/// <summary>
/// Detects the one base64 payload a JSON body declares. For a success
/// response the generator emits a sink variant that decodes it
/// incrementally into a caller-provided <c>IBufferWriter&lt;byte&gt;</c>
/// instead of materializing the response model (and its payload
/// <c>byte[]</c>); for a request body the same detection gates the
/// <c>ReadOnlyMemory&lt;byte&gt;</c> upload overload, which additionally
/// requires the leaf to be a direct, required, non-nullable property.
/// </summary>
/// <remarks>
/// Coverage is deliberately limited to shapes whose payload location is
/// provable from the schema alone:
/// <list type="bullet">
/// <item>the response body itself is <c>type: string, format: byte</c>
/// (path is empty);</item>
/// <item>exactly one <c>format: byte</c> leaf exists in the whole response
/// schema graph, reached through object properties, array items,
/// <c>additionalProperties</c> values, <c>allOf</c> composition and
/// nullable <c>anyOf</c>/<c>oneOf</c> wrappers. Array and map steps become
/// wildcard path segments, so every element's payload is written in
/// document order.</item>
/// </list>
/// Anything else returns <see langword="null"/> and no sink variant is
/// generated: two or more declared base64 leaves, a non-nullable union, a
/// discriminator (a subtype may add payload fields the base schema does not
/// declare), a reference cycle on the walked branch, or a schema graph
/// deeper/larger than the caps below. Free-form object subtrees are not
/// scanned for payloads; the generated scanner matches the declared path
/// exactly, so they cannot produce false payload bytes either.
/// </remarks>
public static class Base64ResponsePathDetector
{
    private const int MaxDepth = 16;
    private const int MaxNodes = 512;

    /// <summary>
    /// Returns the path segments to the single declared base64 leaf
    /// (<see langword="null"/> segment = array element or map value), an
    /// empty array when the body itself is the payload, or
    /// <see langword="null"/> when no provable single payload exists.
    /// </summary>
    public static string?[]? TryDetect(IOpenApiSchema? schema)
    {
        if (schema is null)
        {
            return null;
        }

        var state = new State();
        Walk(schema, path: [], branchReferences: [], state);
        return state is { Failed: false, Found: not null }
            ? state.Found
            : null;
    }

    private sealed class State
    {
        public string?[]? Found { get; set; }
        public bool Failed { get; set; }
        public int Nodes { get; set; }
    }

    private static void Walk(
        IOpenApiSchema schema,
        List<string?> path,
        List<string> branchReferences,
        State state)
    {
        if (state.Failed)
        {
            return;
        }

        if (++state.Nodes > MaxNodes || path.Count > MaxDepth)
        {
            state.Failed = true;
            return;
        }

        // Before reference resolution: a reference may carry a sibling
        // `format: byte` that resolving to the target would drop.
        if (schema.IsBase64())
        {
            if (state.Found is not null)
            {
                state.Failed = true;
                return;
            }

            state.Found = path.ToArray();
            return;
        }

        var referenceId = schema.GetReferenceId();
        if (referenceId is not null)
        {
            if (branchReferences.Contains(referenceId))
            {
                // A cycle could hide a payload at unbounded depth; the
                // location is not provable, so generate nothing.
                state.Failed = true;
                return;
            }

            branchReferences.Add(referenceId);
            try
            {
                Walk(schema.ResolveIfRequired(), path, branchReferences, state);
            }
            finally
            {
                branchReferences.RemoveAt(branchReferences.Count - 1);
            }

            return;
        }

        if (schema.Discriminator is not null)
        {
            state.Failed = true;
            return;
        }

        var anyOf = schema.AnyOf;
        var oneOf = schema.OneOf;
        if (anyOf is { Count: > 0 } || oneOf is { Count: > 0 })
        {
            var variants = anyOf is { Count: > 0 } ? anyOf : oneOf!;
            var nonNull = variants.Where(static x => !x.IsNullType()).ToArray();
            if (nonNull.Length != 1 || variants.Count - nonNull.Length > 1)
            {
                // A real union: which branch carries the payload depends on
                // the runtime value, so no single path is provable.
                state.Failed = true;
                return;
            }

            Walk(nonNull[0], path, branchReferences, state);
            return;
        }

        if (schema.AllOf is { Count: > 0 } allOf)
        {
            foreach (var branch in allOf)
            {
                Walk(branch, path, branchReferences, state);
                if (state.Failed)
                {
                    return;
                }
            }
        }

        if (schema.Properties is { Count: > 0 } properties)
        {
            foreach (var property in properties)
            {
                path.Add(property.Key);
                Walk(property.Value, path, branchReferences, state);
                path.RemoveAt(path.Count - 1);
                if (state.Failed)
                {
                    return;
                }
            }
        }

        if (schema.Items is not null)
        {
            path.Add(null);
            Walk(schema.Items, path, branchReferences, state);
            path.RemoveAt(path.Count - 1);
            if (state.Failed)
            {
                return;
            }
        }

        if (schema.AdditionalProperties is not null)
        {
            path.Add(null);
            Walk(schema.AdditionalProperties, path, branchReferences, state);
            path.RemoveAt(path.Count - 1);
        }
    }
}
