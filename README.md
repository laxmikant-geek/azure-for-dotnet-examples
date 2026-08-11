# Azure for .NET Developers — Examples

Companion code for the GeeksArray series **Azure for .NET Developers** — 8 parts, published
every couple of days. Each row links to the article that walks through the code.

| Part | Article | Code | Topic |
|---|---|---|---|
| 1 | [Subscriptions, Tenants, and Entra ID Explained](https://geeksarray.com/blog/azure-for-dotnet-part-1-subscriptions-tenants-entra-id) | [`01-fundamentals`](01-fundamentals) | Subscriptions, tenants, Entra ID + list resource groups from C# |
| 2 | [Deploy an ASP.NET Core App to App Service the Right Way](https://geeksarray.com/blog/azure-for-dotnet-part-2-app-service-deployment) | [`02-appservice`](02-appservice) | Minimal app deployed to App Service |
| 3 | [Azure SQL, EF Core, and the Firewall Gotchas](https://geeksarray.com/blog/azure-for-dotnet-part-3-azure-sql-ef-core) | [`03-azuresql`](03-azuresql) | EF Core against Azure SQL with retry-on-failure |
| 4 | [Managed Identity — Kill Every Connection String and API Key](https://geeksarray.com/blog/azure-for-dotnet-part-4-managed-identity) | [`04-managed-identity`](04-managed-identity) | Key Vault without secrets via DefaultAzureCredential |
| 5 | [Blob Storage, Queues, and SAS Tokens That Expire Properly](https://geeksarray.com/blog/azure-for-dotnet-part-5-blob-storage-sas) | [`05-storage`](05-storage) | Blobs + user-delegation SAS |
| 6 | [Azure Functions vs Background Services — When Serverless Wins](https://geeksarray.com/blog/azure-for-dotnet-part-6-functions-vs-background-services) | — | Conceptual comparison, no code sample |
| 7 | [Create and Automate VMs with the Azure SDK](https://geeksarray.com/blog/azure-for-dotnet-part-7-vms-azure-sdk) | [`07-vms`](07-vms) | Create a Linux VM with Azure.ResourceManager |
| 8 | [What a Hobby-Scale .NET App Really Costs](https://geeksarray.com/blog/azure-for-dotnet-part-8-real-costs) | [`08-costs`](08-costs) | Hobby-scale cost worksheet |

Browse everything published so far at [geeksarray.com/blog](https://geeksarray.com/blog).

Every project uses `DefaultAzureCredential` — run `az login` once and all samples work
locally; the same code uses managed identity when deployed. `dotnet build` at the root
compiles everything (no Azure account needed to build).
