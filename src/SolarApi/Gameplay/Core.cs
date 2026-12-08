[assembly: MelonLoader.HarmonyDontPatchAll]

namespace SolarApi.Gameplay;

using global::MelonLoader;

internal sealed class Core : MelonMod
{
    public override void OnInitializeMelon()
    {
        Solar<SolarApiMod>.RegisterMod<SolarApiModBuilder>(this);
    }
}
