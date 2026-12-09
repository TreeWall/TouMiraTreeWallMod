using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Modifiers;
using TreeWallMod.Modifiers;

namespace TreeWallMod.Events.Modifiers
{
    public static class ImmortalModiferEvents
    {
        [RegisterEvent(0)]
        public static void BeforeMurderEventHandler(BeforeMurderEvent @event)
        {
            if (@event.Target.HasModifier<ImmortalModifier>() && TutorialManager.InstanceExists)
            {
                @event.Cancel();
            }
        }
    }
}
