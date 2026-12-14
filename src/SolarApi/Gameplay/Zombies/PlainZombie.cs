namespace SolarApi.Gameplay.Zombies;

using Il2CppReloaded.Characters;
using Il2CppReloaded.Gameplay;

using SolarApi.Gameplay.Zombies.Equipment;
using SolarApi.Gameplay.Zombies.Health;

public sealed record PlainZombie : IZombieType
{
    public int? BodyHealth { get; init; }

    public ZombieEquipment<PlainHelmetType>? Helmet { get; init; }

    public ZombieEquipment<PlainShieldType>? Shield { get; init; }

    public bool HoldsFlag { get; init; }

    // public bool? WearsDuckyTube { get; init; }

    public bool HasMultipleVariants =>
        (this.Helmet is not null ? 1 : 0)
        + (this.Shield is not null ? 1 : 0)
        + (this.HoldsFlag ? 1 : 0) > 1;

    public ZombieType GetNativeType()
    {
        if (this.HasMultipleVariants)
        {
            return ZombieType.Normal;
        }

        if (this.Helmet?.Type == PlainHelmetType.TrafficCone)
        {
            return ZombieType.TrafficCone;
        }

        if (this.Helmet?.Type == PlainHelmetType.Pail)
        {
            return ZombieType.Pail;
        }

        if (this.Shield?.Type == PlainShieldType.Door)
        {
            return ZombieType.Door;
        }

        if (this.Shield?.Type == PlainShieldType.TrashCan)
        {
            return ZombieType.TrashCan;
        }

        if (this.HoldsFlag)
        {
            return ZombieType.Flag;
        }

        return ZombieType.Normal;
    }

    public void Initialize(Zombie zombie)
    {
        var skinController = zombie.mController.m_skinController;

        if (this.HasMultipleVariants)
        {
            switch (this.Helmet?.Type)
            {
                case PlainHelmetType.TrafficCone:
                    InitializeHelmet(SkinTracks.Cone.TrackName, HelmType.TrafficCone, 370);
                    break;
                case PlainHelmetType.Pail:
                    InitializeHelmet(SkinTracks.Pail.TrackName, HelmType.Pail, 1100);
                    break;
            }

            switch (this.Shield?.Type)
            {
                case PlainShieldType.Door:
                    InitializeShield(ShieldType.Door, 1100);
                    break;
                case PlainShieldType.TrashCan:
                    InitializeShield(ShieldType.Garbage, 800, 200);
                    break;
            }

            // TODO: this.HoldsFlag

            AddMultiVariantSkin(skinController);
            EnableMultiVariantSkin(zombie, skinController);
        }

        ZombieHealth.ApplyOverride(zombie, this.BodyHealth, ZombieHealthType.Body);
        ZombieHealth.ApplyOverride(zombie, this.Helmet?.Health, ZombieHealthType.Helmet);
        ZombieHealth.ApplyOverride(zombie, this.Shield?.Health, ZombieHealthType.Shield);

        void InitializeHelmet(string name, HelmType helmType, int health)
        {
            zombie.mController.AssignRenderGroupToPrefix(name, 0);
            zombie.mController.AssignRenderGroupToPrefix(TrackNames.Hair, -1);
            zombie.mHelmType = helmType;
            ZombieHealth.ApplyOverride(zombie, health, ZombieHealthType.Helmet);
        }

        void InitializeShield(ShieldType shieldType, int health, int? bodyHealth = null)
        {
            zombie.mShieldType = shieldType;
            ZombieHealth.ApplyOverride(zombie, health, ZombieHealthType.Shield);
            ZombieHealth.ApplyOverride(zombie, bodyHealth, ZombieHealthType.Body);
            zombie.AttachShield();
        }
    }

    private static void AddMultiVariantSkin(CharacterSkinController skinController)
    {
        var skinSetLookup = skinController.m_skinSetLookup;

        if (skinSetLookup.ContainsKey(SkinNames.MultiVariant))
        {
            return;
        }

        var multiVariantSkin = CreateMultiVariantSkin();

        skinSetLookup.Add(SkinNames.MultiVariant, multiVariantSkin);

        SkinSetData CreateMultiVariantSkin()
        {
            var multiVariantSkin = skinSetLookup[SkinNames.Normal];

            var coneAnim = GetSkinEntry(SkinTracks.Cone);
            var bucketAnim = GetSkinEntry(SkinTracks.Pail);
            var doorAnim = GetSkinEntry(SkinTracks.Screendoor);
            var garbageAnim = GetSkinEntry(SkinTracks.GarbageCan);

            // Prevent the hidden garbage track from overriding the door skin
            garbageAnim.m_hiddenSkin = string.Empty;

            multiVariantSkin.m_skins = new(
                [.. multiVariantSkin.m_skins, coneAnim, bucketAnim, doorAnim, garbageAnim]);

            return multiVariantSkin;
        }

        SkinSetEntryData GetSkinEntry(SkinTrack skinTrack)
        {
            var skin = skinSetLookup[skinTrack.SkinName];
            return skin.Skins.First(s => s.SlotTrackName == skinTrack.TrackName);
        }
    }

    private static void EnableMultiVariantSkin(Zombie zombie, CharacterSkinController skinController)
    {
        skinController.SetSkin(SkinNames.MultiVariant);

        SetEquipmentVisibility(
            zombie.mHelmType,
            (SkinTracks.Cone.TrackName, HelmType.TrafficCone),
            (SkinTracks.Pail.TrackName, HelmType.Pail));

        SetEquipmentVisibility(
            zombie.mShieldType,
            (SkinTracks.Screendoor.TrackName, ShieldType.Door),
            (SkinTracks.GarbageCan.TrackName, ShieldType.Garbage));

        void SetEquipmentVisibility<TEnum>(
            TEnum activeType,
            params ReadOnlySpan<(string Track, TEnum Type)> tracks)
            where TEnum : struct, Enum
        {
            foreach (var (track, type) in tracks)
            {
                skinController.SetPrefixHidden(
                    track,
                    !EqualityComparer<TEnum>.Default.Equals(activeType, type));
            }
        }
    }

    public readonly record struct SkinTrack(string SkinName, string TrackName);

    public static class SkinNames
    {
        public const string Normal = "Normal";
        public const string MultiVariant = "MultiVariant";
    }

    public static class TrackNames
    {
        public const string Hair = "anim_hair";
    }

    public static class SkinTracks
    {
        public static readonly SkinTrack Cone = new("Cone", "anim_cone");
        public static readonly SkinTrack Pail = new("Pail", "anim_bucket");
        public static readonly SkinTrack Screendoor = new("Screendoor", "anim_screendoor");
        public static readonly SkinTrack GarbageCan = new("GarbageCan", "trashcan1");
    }
}
