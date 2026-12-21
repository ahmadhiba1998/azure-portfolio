using 'main.bicep'

// 203.0.113.0/24 is a reserved documentation range, not a real address.
// Real deployments should pass your own IP at deploy time.
param sshSourceIp = '203.0.113.10'
