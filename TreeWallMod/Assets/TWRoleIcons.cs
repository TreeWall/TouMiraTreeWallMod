using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace TreeWallMod.TWAssets
{
    public static class TWRoleIcons
    {
        private const string ShortPath = "TreeWallMod.Resources.RoleIcons";

        // crew
        public static LoadableAsset<Sprite> Runner { get; } = new LoadableResourceAsset($"{ShortPath}.Runner.png", TreeWallModPlugin.TWAssembly);
        public static LoadableAsset<Sprite> Psychic { get; } = new LoadableResourceAsset($"{ShortPath}.Psychic.png", TreeWallModPlugin.TWAssembly);
        public static LoadableAsset<Sprite> Syringe { get; } = new LoadableResourceAsset($"{ShortPath}.Syringe.png", TreeWallModPlugin.TWAssembly);
        public static LoadableAsset<Sprite> Captain { get; } = new LoadableResourceAsset($"{ShortPath}.Captain.png", TreeWallModPlugin.TWAssembly);

        // neutral
        public static LoadableAsset<Sprite> Marksman { get; } = new LoadableResourceAsset($"{ShortPath}.Marksman.png", TreeWallModPlugin.TWAssembly);

        // impostor
        public static LoadableAsset<Sprite> Sniper { get; } = new LoadableResourceAsset($"{ShortPath}.Sniper.png", TreeWallModPlugin.TWAssembly);
        public static LoadableAsset<Sprite> SmallSniper { get; } = new LoadableResourceAsset($"{ShortPath}.SmallSniper.png", TreeWallModPlugin.TWAssembly);
    }
}