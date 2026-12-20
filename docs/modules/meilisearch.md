# Meilisearch

[Meilisearch](https://www.meilisearch.com/) is an open-source search engine with typo tolerance, filtering and faceting, and hybrid (keyword and vector) search through a REST API.

Add the following dependency to your project file:

```shell title="NuGet"
dotnet add package Testcontainers.Meilisearch
```

You can start a Meilisearch container instance from any .NET application. Here, we create a container instance and use it in the test class.

=== "Create Container Instance"
    ```csharp
    --8<-- "tests/Testcontainers.Meilisearch.Tests/MeilisearchContainerTest.cs:CreateMeilisearchContainer"
    ```

This example uses xUnit.net's `IAsyncLifetime` interface to manage the lifecycle of the container. The container is started in the `InitializeAsync` method before the test method runs, ensuring that the environment is ready for testing. After the test completes, the container is removed in the `DisposeAsync` method.

=== "Usage Example"
    ```csharp
    --8<-- "tests/Testcontainers.Meilisearch.Tests/MeilisearchContainerTest.cs:UseMeilisearchContainer"
    ```

The test example indexes two documents and runs a search with a typo. Use `GetBaseAddress()` and the master key (`MeilisearchBuilder.DefaultMasterKey`, or the key passed to `WithMasterKey(string)`) to configure the Meilisearch client.

The test example uses the following NuGet dependencies:

=== "Package References"
    ```xml
    --8<-- "tests/Testcontainers.Meilisearch.Tests/Testcontainers.Meilisearch.Tests.csproj:PackageReferences"
    ```

To execute the tests, use the command `dotnet test` from a terminal.

--8<-- "docs/modules/_call_out_test_projects.txt"

## Default configuration

--8<-- "src/Testcontainers.Meilisearch/MeilisearchBuilder.Generated.md"
