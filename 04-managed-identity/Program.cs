// Part 4 — one credential, everywhere: Key Vault without a single secret in config.
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;

var vaultUrl = Environment.GetEnvironmentVariable("KEY_VAULT_URL") ?? "https://YOUR-VAULT.vault.azure.net/";

// Locally: uses your az login. On App Service: uses the managed identity. Same code.
var secrets = new SecretClient(new Uri(vaultUrl), new DefaultAzureCredential());
KeyVaultSecret secret = await secrets.GetSecretAsync("Database--Password");
Console.WriteLine($"Fetched secret '{secret.Name}' (value length {secret.Value.Length}) without any key in config.");
