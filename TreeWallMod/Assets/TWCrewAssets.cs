using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace TreeWallMod.TWAssets
{
    public static class TWCrewAssets
    {
        private const string ShortPath = "TreeWallMod.Resources.CrewButtons";
        public static LoadableAsset<Sprite> RunnerCaffeineSprite { get; } = new LoadableResourceAsset($"{ShortPath}.Caffeine.png", TreeWallModPlugin.TWAssembly);
        public static LoadableAsset<Sprite> PsychicKillGuessSprite { get; } = new LoadableResourceAsset($"{ShortPath}.PsychicActivate.png", TreeWallModPlugin.TWAssembly);
        public static LoadableAsset<Sprite> SyringeInjectSprite { get; } = new LoadableResourceAsset($"{ShortPath}.Inject.png", TreeWallModPlugin.TWAssembly);
        public static LoadableAsset<Sprite> CaptainRevealSprite { get; } = new LoadableResourceAsset($"{ShortPath}.CaptainReveal.png", TreeWallModPlugin.TWAssembly);
        public static LoadableAsset<Sprite> CaptainMotivateSprite { get; } = new LoadableResourceAsset($"{ShortPath}.CaptainMotivate.png", TreeWallModPlugin.TWAssembly);
    }
}