# Azure for .NET Developers — Examples

Companion code for the GeeksArray series **Azure for .NET Developers**
(https://geeksarray.com/blog — 8 parts, one per week).

| Folder | Part | Topic |
|---|---|---|
| `01-fundamentals` | 1 | Subscriptions, tenants, Entra ID + list resource groups from C# |
| `02-appservice` | 2 | Minimal app deployed to App Service |
| `03-azuresql` | 3 | EF Core against Azure SQL with retry-on-failure |
| `04-managed-identity` | 4 | Key Vault without secrets via DefaultAzureCredential |
| `05-storage` | 5 | Blobs + user-delegation SAS |
| `07-vms` | 7 | Create a Linux VM with Azure.ResourceManager |
| `08-costs` | 8 | Hobby-scale cost worksheet |

Every project uses `DefaultAzureCredential` — run `az login` once and all samples work
locally; the same code uses managed identity when deployed. `dotnet build` at the root
compiles everything (no Azure account needed to build).
