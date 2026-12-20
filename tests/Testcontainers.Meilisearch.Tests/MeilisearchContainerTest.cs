namespace Testcontainers.Meilisearch;

public sealed class MeilisearchContainerTest : IAsyncLifetime
{
    // # --8<-- [start:CreateMeilisearchContainer]
    private readonly MeilisearchContainer _meilisearchContainer = new MeilisearchBuilder(TestSession.GetImageFromDockerfile()).Build();
    // # --8<-- [end:CreateMeilisearchContainer]

    public async ValueTask InitializeAsync()
    {
        await _meilisearchContainer.StartAsync()
            .ConfigureAwait(false);
    }

    public ValueTask DisposeAsync()
    {
        return _meilisearchContainer.DisposeAsync();
    }

    // # --8<-- [start:UseMeilisearchContainer]
    [Fact]
    [Trait(nameof(DockerCli.DockerPlatform), nameof(DockerCli.DockerPlatform.Linux))]
    public async Task SearchReturnsIndexedDocument()
    {
        // Given
        var movies = new[] { new Movie("1", "Carol"), new Movie("2", "Wonder Woman") };

        var client = new MeilisearchClient(_meilisearchContainer.GetBaseAddress(), MeilisearchBuilder.DefaultMasterKey);

        var index = client.Index("movies");

        var task = await index.AddDocumentsAsync(movies, "id", TestContext.Current.CancellationToken)
            .ConfigureAwait(true);

        await index.WaitForTaskAsync(task.TaskUid, cancellationToken: TestContext.Current.CancellationToken)
            .ConfigureAwait(true);

        // When
        var result = await index.SearchAsync<Movie>("wondre", cancellationToken: TestContext.Current.CancellationToken)
            .ConfigureAwait(true);

        // Then
        Assert.Equal("2", Assert.Single(result.Hits).Id);
        Assert.Equal(_meilisearchContainer.GetBaseAddress(), _meilisearchContainer.GetConnectionString());
    }
    // # --8<-- [end:UseMeilisearchContainer]

    [Fact]
    [Trait(nameof(DockerCli.DockerPlatform), nameof(DockerCli.DockerPlatform.Linux))]
    public async Task RequestWithoutMasterKeyIsRejected()
    {
        // Given
        var client = new MeilisearchClient(_meilisearchContainer.GetBaseAddress());

        // When
        var exception = await Assert.ThrowsAsync<MeilisearchApiError>(() => client.GetAllIndexesAsync(cancellationToken: TestContext.Current.CancellationToken))
            .ConfigureAwait(true);

        // Then
        Assert.Equal("missing_authorization_header", exception.Code);
    }

    private sealed record Movie(string Id, string Title);
}
