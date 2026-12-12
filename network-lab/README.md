[All projects](../README.md)

# Network services and security

**Cisco Packet Tracer · Two-phase university project**

Can a client on one subnet reach a service on another, and can the same lab support centralized device authentication? I built the lab in two phases so I could verify connectivity before introducing access controls.

## Topology

The first phase connected three routers to three switched LANs, with five client PCs and two servers. In the second phase, I added an inline security appliance on the first LAN.

```mermaid
flowchart TB
    A[Router 0] --- B[Router 2] --- C[Router 1]
    A --- D[ISA appliance, phase 2] --- S0[Switch 0]
    B --- S1[Switch 1]
    C --- S2[Switch 2]
    S0 --- W0[PC 0]
    S0 --- F0[Server 0]
    S1 --- W1[PCs 1 and 2]
    S2 --- W2[PCs 3 and 4]
    S2 --- F1[Server 1]
```

## What I verified

| Phase | Check | Observation in the simulation |
| --- | --- | --- |
| 1 | Routing | Routers learned remote networks through RIPv2. |
| 1 | Address assignment | Clients on separate LANs received DHCP leases. |
| 1 | Network services | I configured DNS and confirmed that clients could reach the HTTP service across subnets. |
| 2 | Device administration | I tested centralized authentication using TACACS+ and RADIUS servers. |
| 2 | Network design | I placed an ISA appliance between the first router and its switch to represent an intrusion prevention system. |

## What the tests establish

Receiving an address confirmed that a client could get a lease. Reaching the web server from another subnet gave separate evidence that routing and application access worked together. I evaluated administration access separately in the second phase.

The appliance placement illustrates the design. The exercise did not measure detection accuracy. The diagram is redrawn from the lab and omits device credentials, private configurations and student identifiers.
