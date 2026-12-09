using MiraAPI.GameOptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using TownOfUs.Modifiers;
using TreeWallMod.Modules;
using TreeWallMod.Options.Roles.Crewmate;
using TreeWallMod.Roles.Crewmate;

namespace TreeWallMod.Modifiers.Crewmate
{
    public sealed class RunnerInteractionModifier : DisabledModifier
    {
        private bool canBeInteractedWith;

        public override string ModifierName => "Runner Interaction Disable";
        public override bool HideOnUi => true;

        public override bool CanBeInteractedWith => canBeInteractedWith;
        public override bool CanReport => true;
        public override bool CanUseAbilities => true;

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            canBeInteractedWith = RunnerRole.canBeInteractedWith(Player);

            if (Player.Data.IsDead)
            {
                RemoveSelf();
            }
        }
    }
}
