// Part 5 — blobs with DefaultAzureCredential + a user-delegation SAS that expires properly.
using Azure.Identity;
using Azure.Storage.Blobs;
using Azure.Storage.Sas;

var accountUrl = Environment.GetEnvironmentVariable("STORAGE_URL") ?? "https://YOURACCOUNT.blob.core.windows.net";
var service = new BlobServiceClient(new Uri(accountUrl), new DefaultAzureCredential());
var container = service.GetBlobContainerClient("uploads");
await container.CreateIfNotExistsAsync();

var blob = container.GetBlobClient($"hello-{DateTime.UtcNow:yyyyMMddHHmmss}.txt");
await blob.UploadAsync(BinaryData.FromString("Hello from GeeksArray!"));
Console.WriteLine($"Uploaded {blob.Name}");

// Short-lived read link — no account keys involved.
Azure.Storage.Blobs.Models.UserDelegationKey delegationKey =
    await service.GetUserDelegationKeyAsync(
        new Azure.Storage.Blobs.Models.BlobGetUserDelegationKeyOptions(DateTimeOffset.UtcNow.AddMinutes(15)));
var sas = new BlobSasBuilder(BlobSasPermissions.Read, DateTimeOffset.UtcNow.AddMinutes(15))
{
    BlobContainerName = container.Name,
    BlobName = blob.Name
};
var sasUri = new BlobUriBuilder(blob.Uri)
{
    Sas = sas.ToSasQueryParameters(delegationKey, service.AccountName)
}.ToUri();
Console.WriteLine($"15-minute read link: {sasUri}");
