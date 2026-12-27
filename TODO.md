# Panteleimon backend TODO

Living list. TBD marks unchosen or unverified items. Last updated: 2026-12-27.

Rule: think and agree first, code last.
The SRS is parked for now.

## 0. PostgreSQL

- [x] Move from SQL Server to PostgreSQL (PostGIS): provider, one new initial migration, tests, connection string, `Utils/` scripts
- [x] Keep name uniqueness case-insensitive (PostgreSQL compares case-sensitively by default)

## 1. End to end: order to notification

Scope: take an order, plan deliveries, command the vehicle, track it, notify the user.

- [ ] Route graph (first): import `city.osm`, find routes from the pharmacy to the doors
  - Fetched over HTTP from the simulator only when the local file is missing (delete the file by hand to refresh)
  - Road crossings are penalised in the path cost (value TBD)
  - The mission holds only sharp turns and forks; the CC follows the sidewalk by vision in between
  - Up to 4 stops per trip for now, optimise later
  - `WaypointReducer` stays separate from route planning
  - No QGroundControl export: the server commands the vehicle itself
  - Unit tests after the end-to-end flow works reasonably well
- [ ] CC sidewalk following by vision, from the start (Drive; sidewalks are flat and regular), with carrot following in GUIDED
- [ ] Orders: intake
- [ ] Delivery planning: one trip has several stops (the model allows it from the start)
- [ ] Vehicle control: MAVLink missions to the simulator (today done by hand through QGroundControl)
- [ ] Vehicle tracking: telemetry, position, state
- [ ] User notification (channel TBD)

## 2. Error structure

- [ ] Review along the way whether the error tree (idea: something like Haskell `ErrorT`) is over-engineered

## Admin console (prototype)

- [ ] Browser console to watch the vehicle: map, a few buttons, warning lamps. Angular (TBD)
- [ ] First role: Admin of the single operational area
- [ ] Plain CRUD screens stay in Blazor

## Server duties required by the Drive design

Source: `PanteleimonDrive/docs/components.md`.

- [ ] Locker module serial number to colour table
- [ ] One-time unlock / QR tokens, audit of unlock attempts
- [ ] Dock heartbeat over LTE every 10 minutes (protocol TBD)
- [ ] Range calculator (modules, weather, battery) used by the planner
- [ ] Video from the vehicle (protocol TBD)
- [ ] Telephony line for code-based unlock

## Other repositories, needed along the way

- [ ] Drive: sidewalk tracking (only the infrastructure exists), to be designed together with the backend
- [ ] Sim: extend as the server needs it (below)

## Simulation (RoverDeliverySim)

Today battery voltage, current and charge are constants. Wave order is proposed, TBD.

Wave 1, needed by the planner:

- [ ] Battery (4S LiFePO4): charge, voltage, current; drain from driving, Peltier, electronics; charging at the dock; no charging below 0 degC
- [ ] Outside temperature
- [ ] Heightmap: slower speed and higher consumption on slopes (data source TBD)
- [ ] Dock: arrival, charging, pre-cooling

Wave 2, the cargo:

- [ ] Locker modules: air, cold side and hot side temperature; Peltier with PRECOOL / HOLD / SAFE
- [ ] Locks, latches, hatch, NFC package presence
- [ ] Battery compartment heater, fan

Priority for navigation:

- [ ] Pedestrians and cars, seen by the lidar
- [ ] Small position noise (RTK-like), so that sidewalk following is not trivial

Later:

- [ ] GNSS fix quality (RTK fixed / float / plain), LTE link loss, CC heartbeat loss
- [ ] Random trouble generator: stuck or silent module, hatch not closing
- [ ] Curbs (down ranger), emergency stop

Lockers are emulated in Renode with the real firmware (all 16, no C# stub).

- [ ] Drive: give lockers their own CAN address (today every locker reacts to the same ID)
- [ ] Check that Renode keeps up with all nodes (not tested)
