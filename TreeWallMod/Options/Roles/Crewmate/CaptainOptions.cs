using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities;
using TreeWallMod.Roles.Crewmate;

namespace TreeWallMod.Options.Roles.Crewmate
{
    public sealed class CaptainOptions : AbstractOptionGroup<CaptainRole>
    {
        public override string GroupName => "Captain";

        [ModdedNumberOption("Psychic killer guess cd", 10f, 120f, 10f, MiraNumberSuffixes.Seconds)]
        public float CaptainMotivateCooldown { get; set; } = 30f;

        public ModdedEnumOption<CaptainRevealType> CaptainReveal { get; set; } = 
            new("", "Captain Reveal Condition", CaptainRevealType.CompleteTasks,
                [
                    "Complete All tasks", 
                    "Can Reveal without completing tasks"
                ]);

        public ModdedNumberOption MeetingsNeeded { get; set; } = new(
            "Meetings required before Reveal", 1, 0, 5, 1, MiraNumberSuffixes.None)
        {
            Visible = () => OptionGroupSingleton<CaptainOptions>.Instance.CaptainReveal.Value == CaptainRevealType.NoTasks,
        };
    }

    public enum CaptainRevealType
    {
        CompleteTasks,
        NoTasks
    }
}
