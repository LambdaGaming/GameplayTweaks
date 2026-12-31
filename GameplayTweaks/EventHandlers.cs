using LabApi.Events.Arguments.Scp914Events;
using LabApi.Events.Arguments.ServerEvents;
using LabApi.Events.CustomHandlers;
using LabApi.Features.Extensions;
using LabApi.Features.Wrappers;
using MapGeneration.Holidays;
using MEC;
using PlayerRoles;
using PlayerRoles.RoleAssign;
using UnityEngine;
using static GameplayTweaks.GameplayTweaks;

namespace GameplayTweaks;

public class EventHandlers : CustomEventsHandler
{
	private IEnumerator<float> SetScp()
	{
		yield return Timing.WaitForSeconds( 3f );
		List<RoleTypeId> chosenRoles = [];
		RoleTypeId[] roles = [];

		// Only add SCPs to extra spawn pool if they're not already in the main one
		if ( !HolidayUtils.IsHolidayActive( HolidayType.Halloween ) )
			roles.Append( RoleTypeId.Scp3114 );
		if ( Player.List.Count < 8 )
			roles.Append( RoleTypeId.Scp096 );
		if ( roles.Length == 0 )
			yield break;

		foreach ( Player ply in Player.List )
		{
			int r = UnityEngine.Random.Range( 0, 6 );
			if ( ply.IsSCP && r == 1 )
			{
				RoleTypeId randRole = roles[UnityEngine.Random.Range( 0, roles.Length )];

				// Don't assign multiple players to the same SCP
				if ( chosenRoles.Contains( randRole ) )
					continue;

				// Respect player's SCP preferences
				bool foundPref = ScpSpawnPreferences.Preferences.TryGetValue( ply.Connection.connectionId, out ScpSpawnPreferences.SpawnPreferences prefs );
				if ( !foundPref || prefs.OptOutOfScp )
					continue;

				if ( randRole == RoleTypeId.Scp096 )
				{
					prefs.Preferences.TryGetValue( RoleTypeId.Scp096, out int pref096 );
					if ( pref096 < 0 )
						continue;
				}

				ply.SetRole( randRole, RoleChangeReason.RoundStart );
				chosenRoles.Add( randRole );
			}
		}
	}

	public override void OnServerRoundStarted()
	{
		if ( Instance.Config.ExtendedSpawnPool )
		{
			Timing.RunCoroutine( SetScp() );
		}
	}

	private bool resetFriendlyFire;
	public override void OnServerWaitingForPlayers()
	{
		if ( resetFriendlyFire )
		{
			Server.FriendlyFire = false;
			resetFriendlyFire = false;
		}
	}

	public override void OnServerRoundEnded( RoundEndedEventArgs ev )
	{
		if ( Instance.Config.EndRoundFriendlyFire && !Server.FriendlyFire )
		{
			Server.FriendlyFire = true;
			resetFriendlyFire = true;
		}
	}

	public override void OnServerCassieQueuingAnnouncement( CassieQueuingAnnouncementEventArgs ev )
	{
		// Kinda hacky but it works
		string disabled = Instance.Config.DisabledRespawnAnnouncements;
		string content = ev.Announcement.Payload.Content;
		if ( ( disabled.Contains( "MTFWave" ) && content.Contains( "MTFUNIT" ) ) ||
			( disabled.Contains( "MTFMiniWave" ) && content.Contains( "NINETAILEDFOXBACKUPUNIT" ) ) ||
			( disabled.Contains( "ChaosWave" ) && content.Contains( "CHAOSINSURGENCY" ) ) ||
			( disabled.Contains( "ChaosMiniWave" ) && content.Contains( "HOSTILEFORCES" ) ) )
        {
            ev.IsAllowed = false;
        }
    }

	public override void OnServerDeadmanSequenceActivating( DeadmanSequenceActivatingEventArgs ev )
	{
		ev.IsAllowed = !Instance.Config.DisableDeadmansSwitch;
	}

	public override void OnScp914ProcessingPlayer( Scp914ProcessingPlayerEventArgs ev )
	{
		if ( Instance.Config.Allow914PlayerDowngrades )
		{
			if ( ev.KnobSetting == Scp914.Scp914KnobSetting.Coarse && ev.Player.Role == RoleTypeId.Scientist )
			{
				ev.Player.SetRole( RoleTypeId.ClassD, RoleChangeReason.Respawn, RoleSpawnFlags.None );
				ev.Player.Position = ev.NewPosition;
			}
			else if ( ev.KnobSetting == Scp914.Scp914KnobSetting.Rough && ev.Player.Role == RoleTypeId.ClassD )
			{
				ev.Player.Kill( "Crushed by unknown means" );
			}
		}
		if ( Instance.Config.Scp914TeleportChance > 0 && ev.KnobSetting == Scp914.Scp914KnobSetting.VeryFine )
		{
			float chance = UnityEngine.Random.Range( 0f, 100f );
			if ( chance <= Instance.Config.Scp914TeleportChance )
			{
				RoleTypeId[] roles = {
					RoleTypeId.ClassD, RoleTypeId.Scientist, RoleTypeId.ChaosConscript,
					RoleTypeId.NtfCaptain, RoleTypeId.FacilityGuard, RoleTypeId.Scp049,
					RoleTypeId.Scp096, RoleTypeId.Scp106, RoleTypeId.Scp173,
					RoleTypeId.Scp3114, RoleTypeId.Scp939
				};
				RoleTypeId randRole = roles.RandomItem();
				randRole.TryGetRandomSpawnPoint( out Vector3 pos, out float rot );
				ev.NewPosition = pos;
			}
		}
	}
}
