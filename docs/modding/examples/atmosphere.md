# Gas and liquid in a device

A thing can carry its own gas volume. Create an `Atmosphere` with the volume you want and assign it to the thing's `InternalAtmosphere`. The game then saves it with the world and simulates it like any other atmosphere: temperature, pressure, mixing and liquids all work without extra code.

Moving gas in and out works through pipe networks. Pumps, valves and other inline devices inherit from `DeviceInputOutput`, which gives you an input and an output network. To move gas between two atmospheres, use the helpers in `AtmosphereHelper` (`MoveToEqualize`, `MoveVolume`, `MoveLiquidVolume` and friends). They handle the physics, you only decide how much and in which direction.

Do the transfer in `OnAtmosphericTick`, which runs on the atmospherics thread. Don't touch Unity objects there.

The quickest start is a base game device that does something close to what you want. Copy its approach, and read its code before you write your own transfer logic.

Things that move, like vehicles, should not be part of a pipe network. Keep a standalone atmosphere on the vehicle and transfer to a fixed station while it stands still.

Players breathing inside your thing is a separate problem. The game checks the world atmosphere at a player's position, so a cabin needs extra work.
