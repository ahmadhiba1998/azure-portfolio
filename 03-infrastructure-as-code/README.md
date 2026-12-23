# Infrastructure as code with a CI/CD pipeline

A virtual network and a network security group (NSG) defined in Bicep and deployed to Azure by a GitHub Actions pipeline. Nobody clicks around in the portal: every change goes through code, a validation step and a what-if preview before it reaches Azure.

## Architecture
```
GitHub repo --(manual "Run workflow")--> GitHub Actions
   validate (Bicep build) --> what-if (preview) --> deploy
                                  |
                  OIDC login: GitHub proves "I am ahmadhiba1998/azure-portfolio"
                                  v
                Entra app registration  --Contributor on rg-iac-demo only-->  Azure
```

## Azure services used
| Resource | Name | Purpose |
|---|---|---|
| Resource group | `rg-iac-demo` | The only scope the pipeline can touch |
| Virtual network + subnet | `vnet-iac-demo` / `snet-app` | Private address space (10.1.0.0/16) |
| Network security group | `nsg-vnet-iac-demo` | Allows SSH only from one trusted address |
| App registration | `github-azure-portfolio` | Identity the pipeline logs in as |

The network is built by a reusable module (`modules/network.bicep`) called from `main.bicep`. Settings live in `main.bicepparam`. The SSH address there is a documentation placeholder (`203.0.113.10`), so no real IP is stored in the repo.

## The pipeline (`.github/workflows/infra-03.yml`)
| Job | When it runs | What it does |
|---|---|---|
| `validate` | Every run | Builds the Bicep and fails on mistakes |
| `what-if` | After validate | Logs in to Azure and previews the changes without making them |
| `deploy` | Manual run, choice "deploy" | Creates the resources |
| `destroy` | Manual run, choice "destroy" | Empties the resource group (the group itself is kept, because the pipeline's permission is scoped to it) |

Nothing deploys without a manual click.

![Pipeline run: validate, what-if and deploy all succeeded](images/01-pipeline-run.png)

The `what-if` job previews the change before anything is created. The `+` marks a resource that will be added (here the NSG and its SSH rule):

![What-if preview](images/04-what-if-preview.png)

After `deploy`, the resource group contains the virtual network and the NSG in West US 2:

![Resources in rg-iac-demo](images/05-resource-group.png)

## How GitHub logs in to Azure without a password
The pipeline uses **OIDC with a federated credential**. I created an app registration (an identity for a program) and told Entra ID to trust tokens issued by GitHub, but only when they come from this repository. There is no client secret to store, rotate or leak. The identity has **Contributor on `rg-iac-demo` only**, so it cannot touch anything else in the subscription.

The app registration has no certificate or secret, only the federated trust:

![App registration overview](images/02-app-registration.png)

Two federated credentials, one for the `main` branch and one for pull requests, both limited to this repository:

![Federated credentials](images/03-federated-credentials.png)

On the resource group, the pipeline's identity (`github-azure-portfolio`, a service principal) has the **Contributor** role and nothing broader:

![IAM role assignment](images/06-iam-contributor.png)

### Federated credential vs. normal credential
| | Client secret (normal) | Federated credential (OIDC) |
|---|---|---|
| What GitHub stores | A password | Nothing secret (only IDs) |
| Lifetime | Long-lived until it expires or is rotated | A short-lived token per run |
| If the repo leaks | The password can be used from anywhere | Useless outside this repo's workflows |
| Maintenance | Must be rotated before it expires | None |

## Cost
Target: **$0**. A VNet and an NSG are free, and there are no VMs. An empty resource group costs nothing.

## How to run
1. Repo, **Actions** tab, **infra-03**, **Run workflow**, choose `deploy`.
2. Check the three jobs go green, then confirm the resources in `rg-iac-demo`.
3. Run it again with `destroy` to empty the group.

The repo needs three secrets: `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, `AZURE_SUBSCRIPTION_ID`. They are identifiers, not passwords.

## What I learned
- **Infrastructure as code in a pipeline:** validate, preview with what-if, then deploy, so every change is reviewed and repeatable.
- **Passwordless authentication:** federated credentials let GitHub prove its identity to Azure with no stored secret.
- **Least privilege:** the identity can only act inside one resource group.
- **Troubleshooting:** my first run failed at the login step with `AADSTS700213: No matching federated identity record`. The job log showed the exact subject GitHub sent, which included numeric IDs for the owner and repo (`repo:<owner>@<id>/<repo>@<id>:ref:refs/heads/main`). My credential used the plain `owner/repo` name, so Azure did not match it. I updated both credentials to the subject shown in the log and re-ran successfully. Reading the error and the token details in the log pinpointed it.

## Clean up
Run the workflow with `destroy`. To remove the pipeline's access completely, delete the `github-azure-portfolio` app registration in Entra ID and the three repository secrets.
