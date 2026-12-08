using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace TreeWallMod.TWAssets
{
    public static class TWModifAssets
    {
        private const string ShortPath = "TreeWallMod.Resources.ModifAssets";
        public static LoadableAsset<Sprite> HeadlessModifierSprite { get; } = new LoadableResourceAsset($"{ShortPath}.Headless.png", TreeWallModPlugin.TWAssembly);
        public static LoadableAsset<Sprite> WEEEModifierSprite { get; } = new LoadableResourceAsset($"{ShortPath}.WEEE.png", TreeWallModPlugin.TWAssembly);

        public static LoadableAsset<Sprite> StrechSprite { get; } = new LoadableResourceAsset($"{ShortPath}.Strech.png", TreeWallModPlugin.TWAssembly);
    }
}
