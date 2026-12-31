using LabApi.Events.CustomHandlers;
using LabApi.Features;
using LabApi.Loader.Features.Plugins;

namespace GameplayTweaks;

public class GameplayTweaks : Plugin<Config>
{
	public override string Name => "Gameplay Tweaks";
	public override string Description => "Contains various gameplay tweaks.";
	public override string Author { get; } = "OPGman";
    public override Version Version => new( 2, 0, 0 );
    public override Version RequiredApiVersion { get; } = new Version( LabApiProperties.CompiledVersion );

	public static GameplayTweaks Instance = null!;
	public EventHandlers Events { get; } = new();

	public override void Enable()
	{
		Instance = this;
		CustomHandlersManager.RegisterEventsHandler( Events );
	}

	public override void Disable()
	{
		Instance = null!;
		CustomHandlersManager.UnregisterEventsHandler( Events );
	}
}
