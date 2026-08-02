// Part 1 — list resource groups using DefaultAzureCredential (az login locally).
using Azure.Identity;
using Azure.ResourceManager;

var arm = new ArmClient(new DefaultAzureCredential());
var subscription = await arm.GetDefaultSubscriptionAsync();
Console.WriteLine($"Subscription: {subscription.Data.DisplayName} ({subscription.Data.SubscriptionId})");

await foreach (var rg in subscription.GetResourceGroups())
    Console.WriteLine($"  {rg.Data.Name}  [{rg.Data.Location}]");
