using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using TreeWallMod.Roles.Imposter;

namespace TreeWallMod.Options.Roles.Imposter
{
    public sealed class SniperOptions : AbstractOptionGroup<SniperRole>
    {
        public override string GroupName => "Sniper";

        [ModdedNumberOption("Tongue travel time", 0.5f, 3f, 0.5f, MiraAPI.Utilities.MiraNumberSuffixes.Seconds)]
        public float TongueTravelTime { get; set; } = 1f;

        [ModdedToggleOption("Drag body")]
        public bool DragBody { get; set; } = true;

        [ModdedToggleOption("Get reduced cooldown if sniper misses")]
        public bool ReducedCdToggle { get; set; } = false;

        public ModdedNumberOption ReducedCd { get; } = new("Reduced Cooldown", 10f, 5f, 60f, 5f, MiraAPI.Utilities.MiraNumberSuffixes.Seconds)
        {
            Visible = () => OptionGroupSingleton<SniperOptions>.Instance.ReducedCdToggle
        };
    }
}
