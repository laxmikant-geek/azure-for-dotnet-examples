// Part 7 — create a Linux VM with the modern Azure.ResourceManager SDK. Everything lives in
// one resource group, so cleanup is a single DeleteAsync.
using Azure;
using Azure.Core;
using Azure.Identity;
using Azure.ResourceManager;
using Azure.ResourceManager.Compute;
using Azure.ResourceManager.Compute.Models;
using Azure.ResourceManager.Network;
using Azure.ResourceManager.Network.Models;
using Azure.ResourceManager.Resources;

var location = AzureLocation.CentralIndia;
var sshPublicKey = Environment.GetEnvironmentVariable("SSH_PUBLIC_KEY")
    ?? throw new InvalidOperationException("Set SSH_PUBLIC_KEY (contents of ~/.ssh/id_ed25519.pub).");

var arm = new ArmClient(new DefaultAzureCredential());
var subscription = await arm.GetDefaultSubscriptionAsync();

var rgLro = await subscription.GetResourceGroups()
    .CreateOrUpdateAsync(WaitUntil.Completed, "demo-vm-rg", new ResourceGroupData(location));
var rg = rgLro.Value;
Console.WriteLine("Resource group ready.");

var vnet = (await rg.GetVirtualNetworks().CreateOrUpdateAsync(WaitUntil.Completed, "demo-vnet",
    new VirtualNetworkData
    {
        Location = location,
        AddressPrefixes = { "10.0.0.0/16" },
        Subnets = { new SubnetData { Name = "default", AddressPrefix = "10.0.0.0/24" } }
    })).Value;

var publicIp = (await rg.GetPublicIPAddresses().CreateOrUpdateAsync(WaitUntil.Completed, "demo-ip",
    new PublicIPAddressData { Location = location, PublicIPAllocationMethod = NetworkIPAllocationMethod.Static })).Value;

var nic = (await rg.GetNetworkInterfaces().CreateOrUpdateAsync(WaitUntil.Completed, "demo-nic",
    new NetworkInterfaceData
    {
        Location = location,
        IPConfigurations =
        {
            new NetworkInterfaceIPConfigurationData
            {
                Name = "primary",
                Primary = true,
                Subnet = new SubnetData { Id = vnet.Data.Subnets[0].Id },
                PublicIPAddress = new PublicIPAddressData { Id = publicIp.Id }
            }
        }
    })).Value;

var vmData = new VirtualMachineData(location)
{
    HardwareProfile = new VirtualMachineHardwareProfile { VmSize = VirtualMachineSizeType.StandardB1S },
    OSProfile = new VirtualMachineOSProfile
    {
        AdminUsername = "azureuser",
        ComputerName = "demo-vm",
        LinuxConfiguration = new LinuxConfiguration
        {
            DisablePasswordAuthentication = true,
            SshPublicKeys = { new SshPublicKeyConfiguration
            {
                Path = "/home/azureuser/.ssh/authorized_keys",
                KeyData = sshPublicKey
            } }
        }
    },
    StorageProfile = new VirtualMachineStorageProfile
    {
        ImageReference = new ImageReference
        {
            Publisher = "Canonical", Offer = "ubuntu-24_04-lts", Sku = "server", Version = "latest"
        }
    },
    NetworkProfile = new VirtualMachineNetworkProfile
    {
        NetworkInterfaces = { new VirtualMachineNetworkInterfaceReference { Id = nic.Id, Primary = true } }
    }
};

var vm = (await rg.GetVirtualMachines().CreateOrUpdateAsync(WaitUntil.Completed, "demo-vm", vmData)).Value;
Console.WriteLine($"VM ready: ssh azureuser@{publicIp.Data.IPAddress}");
Console.WriteLine("Cleanup when done: az group delete -n demo-vm-rg --yes");
