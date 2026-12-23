using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using BlueBillywig.Sapi.Contracts;
using BlueBillywig.Sapi.Types;
using BlueBillywig.Sapi.Util;

namespace BlueBillywig.Sapi.Entities;

/// <summary>CRUD operations on <c>/sapi/playlist</c>.</summary>
public sealed class Playlist : Entity, IListable, IGettable, ICreatable<PlaylistProps>, IUpdatable<PlaylistProps>, IDeletable
{
    private const string Path = "/sapi/playlist";

    /// <summary>Creates the entity.</summary>
    public Playlist(Sdk sdk) : base(sdk) { }

    /// <inheritdoc />
    public Task<SapiResponse> ListAsync(int limit = 15, int offset = 0, string sort = "createddate desc", CancellationToken cancellationToken = default)
        => Sdk.SendRequestAsync("GET", Path, new RequestOptions { Query = QueryParams.Build(("limit", limit), ("offset", offset), ("sort", sort)) }, cancellationToken);

    /// <inheritdoc />
    public Task<SapiResponse> GetAsync(string id, CancellationToken cancellationToken = default)
        => Sdk.SendRequestAsync("GET", $"{Path}/{Uri.EscapeDataString(id)}", null, cancellationToken);

    /// <inheritdoc cref="GetAsync(string, CancellationToken)" />
    public Task<SapiResponse> GetAsync(long id, CancellationToken cancellationToken = default)
        => GetAsync(id.ToString(CultureInfo.InvariantCulture), cancellationToken);

    /// <inheritdoc />
    public Task<SapiResponse> CreateAsync(PlaylistProps props, CancellationToken cancellationToken = default)
        => Sdk.SendRequestAsync("PUT", Path, new RequestOptions { Json = props }, cancellationToken);

    /// <summary>
    /// Updates a playlist. SAPI does not keep every field that is left out: send at least
    /// <c>listtype</c>, <c>status</c>, <c>cat</c> and the contents (<c>items</c> or the query) with
    /// every update (see the README). The id is also sent in the body, over an <c>id</c> in the properties;
    /// <paramref name="props" /> itself is not changed.
    /// </summary>
    public Task<SapiResponse> UpdateAsync(string id, PlaylistProps props, CancellationToken cancellationToken = default)
    {
        // SAPI creates a new playlist when the body has no id, whatever the URL says.
        // Copied into a case-sensitive object: SerializeToNode would follow the case-insensitive
        // options, keep the spelling of an "Id" key and refuse keys that differ only in case.
        var body = new JsonObject();
        if (props is not null)
        {
            foreach (var property in JsonSerializer.SerializeToElement(props, SapiJson.Options).EnumerateObject())
            {
                body[property.Name] = JsonNode.Parse(property.Value.GetRawText());
            }
        }
        body["id"] = id;
        return Sdk.SendRequestAsync("PUT", $"{Path}/{Uri.EscapeDataString(id)}", new RequestOptions { Json = body }, cancellationToken);
    }

    /// <inheritdoc cref="UpdateAsync(string, PlaylistProps, CancellationToken)" />
    public Task<SapiResponse> UpdateAsync(long id, PlaylistProps props, CancellationToken cancellationToken = default)
        => UpdateAsync(id.ToString(CultureInfo.InvariantCulture), props, cancellationToken);

    /// <inheritdoc />
    public Task<SapiResponse> DeleteAsync(string id, CancellationToken cancellationToken = default)
        => Sdk.SendRequestAsync("DELETE", $"{Path}/{Uri.EscapeDataString(id)}", null, cancellationToken);

    /// <inheritdoc cref="DeleteAsync(string, CancellationToken)" />
    public Task<SapiResponse> DeleteAsync(long id, CancellationToken cancellationToken = default)
        => DeleteAsync(id.ToString(CultureInfo.InvariantCulture), cancellationToken);
}
