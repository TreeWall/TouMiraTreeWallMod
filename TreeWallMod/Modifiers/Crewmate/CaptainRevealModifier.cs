using TownOfUs.Modifiers;
using TownOfUs.Roles.Crewmate;
using TreeWallMod.Roles.Crewmate;
using UnityEngine;

namespace TreeWallMod.Modifiers.Crewmate
{
    public sealed class CaptainRevealModifier : BaseRevealModifier
    {
        public override string ModifierName => "Captain Reveal";
        public override Color? NameColor => Colors.Captain;

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (Player.Data.Role is CaptainRole captain)
            {
                Visible = captain.Revealed;
            }
            else
            {
                Visible = false;
            }
        }
    }
}
