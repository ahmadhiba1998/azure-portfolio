# Network and secure VM

A private virtual network in Azure with a Linux VM that only I can reach over SSH. Built with Bicep so it can be recreated with one command.

## Architecture
```
Internet --(SSH, port 22, only from my IP)--> NSG --> Subnet 10.0.1.0/24 --> Ubuntu VM
                                          VNet 10.0.0.0/16 (West US 2)
```

## Azure services used
| Resource | Name | Purpose |
|---|---|---|
| Virtual network + subnet | `vnet-portfolio` / `snet-vm` | Private address space |
| Network security group | `nsg-vm` | Firewall: allow SSH only from my public IP |
| Public IP (Standard) | `pip-vm` | Address to connect to |
| Network interface | `nic-vm` | Attaches the VM to the subnet |
| Virtual machine | `vm-portfolio` | Ubuntu 24.04, `Standard_B2ats_v2`, SSH key login only |

## Cost
Target: **$0**. The VNet and NSG are free. The VM uses the free-account B-series hours or credit. I deployed, took screenshots, and deleted the resource group the same day. No Bastion or Firewall, because they cost money.

## How to deploy
Run from this folder. Your IP and public key are passed in as parameters so they are never stored in the repo.

```powershell
az group create --name rg-portfolio-network --location westus2
az deployment group what-if --resource-group rg-portfolio-network --template-file main.bicep --parameters myIp=<your-public-ip> sshPublicKey="<contents of your .pub file>"
az deployment group create  --resource-group rg-portfolio-network --template-file main.bicep --parameters myIp=<your-public-ip> sshPublicKey="<contents of your .pub file>"
ssh -i ~/.ssh/<your-key> azureuser@<vm-public-ip>
```

## Result
All six resources deployed to West US 2:

![Resources in the resource group](images/01-resource-group.png)

The NSG allows inbound SSH (port 22) only from my IP. Azure's default rules deny all other inbound traffic:

![NSG rules](images/02-nsg-rules.png)

The VM is running Ubuntu 24.04 on a B2ats v2 size:

![VM overview](images/03-vm-running.png)

Connected with SSH key authentication (password login disabled):

![SSH session](images/04-ssh-session.png)

## What I learned
- How a VNet, subnet, NSG, NIC, public IP and VM fit together, and which are free.
- Writing the whole setup in Bicep and previewing changes with `what-if` before deploying.
- **Troubleshooting:** my first deployment was in East US, but every B-series (low-cost) VM size failed with `SkuNotAvailable` (capacity restrictions in that region). I used `az deployment group validate` to test sizes and regions without creating anything, found `Standard_B2ats_v2` worked in West US 2, and redeployed there. Capacity is regional and changes over time, so it is worth validating before building.
- Keeping secrets out of the repo: IP and SSH public key are parameters, and the private key stays on my machine.

## Clean up
`az group delete --name rg-portfolio-network --yes`
