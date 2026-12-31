using System.ComponentModel;

namespace GameplayTweaks;

public class Config
{
	[Description( "Whether or not 096 and 3114 should be added to the regular spawn pool." )]
	public bool ExtendedSpawnPool { get; set; } = true;

	[Description( "Which types of respawn announcements should be disabled. Leave blank for none and separate multiple values with a space. Available options: MTFWave, MTFMiniWave, ChaosWave, ChaosMiniWave" )]
	public string DisabledRespawnAnnouncements { get; set; } = "ChaosWave ChaosMiniWave";

	[Description( "Whether or not the Alpha Warhead deadman's switch is disabled." )]
	public bool DisableDeadmansSwitch { get; set; } = true;

	[Description( "Whether or not the downgrading of Scientists and Class Ds in SCP-914 is allowed." )]
	public bool Allow914PlayerDowngrades { get; set; } = true;

	[Description( "Chance of players being teleported to a random location when using SCP-914 on very fine. Set to 0 to disable." )]
	public double Scp914TeleportChance { get; set; } = 5;

	[Description( "Whether or not friendly fire should be enabled after the round ends." )]
	public bool EndRoundFriendlyFire { get; set; } = true;
}
