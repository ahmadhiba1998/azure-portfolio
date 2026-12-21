param location string = resourceGroup().location
param sshSourceIp string

module network 'modules/network.bicep' = {
  name: 'network'
  params: {
    location: location
    vnetName: 'vnet-iac-demo'
    sshSourceIp: sshSourceIp
  }
}

output vnetId string = network.outputs.vnetId
