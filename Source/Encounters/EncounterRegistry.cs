namespace Markwardt.ZombieSurvival;

/// <summary>The catalog of encounter rules: one instance of every kind.</summary>
public static class EncounterRegistry
{
    private static readonly Dictionary<EncounterKind, IEncounter> all = new IEncounter[]
    {
        new TravelerEncounter(),
        new RoadblockEncounter(),
        new DogEncounter(),
        new LootersEncounter(),
        new RadioEncounter(),
        new ShrineEncounter(),
        new SoldierEncounter(),
        new GasLeakEncounter(),
        new PowerLineEncounter(),
        new ShutterEncounter(),
        new CourierEncounter(),
        new HunterCampEncounter(),
        new CheckpointEncounter(),
        new StuckSurvivorEncounter(),
        new CampfireEncounter(),
        new GraffitiEncounter(),
        new ShopkeeperEncounter(),
        new FloodedUnderpassEncounter(),
        new SchoolBusEncounter(),
        new MusicianEncounter(),
        new MechanicEncounter(),
        new BakeSaleEncounter(),
        new ArcherBlindEncounter(),
        new WellEncounter(),
        new SoupCartEncounter(),
        new CyclistEncounter(),
        new NightWatcherEncounter(),
        new BleedingEncounter(),
    }.Concat(FoundEncounter.Fifth()).Concat(FoundEncounter.Sixth()).Concat(FoundEncounter.Seventh()).Concat(FoundEncounter.Ninth()).Concat(FoundEncounter.Tenth()).Concat(Twelfth()).Concat(Seventeenth()).Concat(Daily()).ToDictionary(e => e.Kind);

    private static IEnumerable<IEncounter> Twelfth()
        => [new QuarantineFamilyEncounter(), new TippedAmbulanceEncounter(), new RefugeeBusEncounter(), new KeypadDropEncounter(), new WindowShopEncounter(), new WallDogEncounter(), new LoudspeakerTruckEncounter(), new BurningCarEncounter(), new SniperPerchEncounter(), new MemorialWallEncounter()];

    private static IEnumerable<IEncounter> Seventeenth()
        => [new TriageTentEncounter(), new RopeBasketEncounter(), new VendingMachineEncounter(), new StalledCarEncounter(), new PigeonLoftEncounter(), new RainCatcherEncounter(), new PedalChargerEncounter(), new FerryDockEncounter(), new DisinfectionArchEncounter(), new PostalCartEncounter()];

    private static IEnumerable<IEncounter> Daily()
        => [new LooseHensEncounter(), new GullCatchEncounter(), new CrashedDroneEncounter(), new RingingPhoneEncounter(), new MedicCoolerEncounter(), new LeafletBundleEncounter(), new BatteryTrolleyEncounter(), new StewPotEncounter(), new SnaggedKiteEncounter(), new TreedCatEncounter(), new FallenHiveEncounter(), new WorkLampEncounter()];

    /// <summary>Gets every kind of encounter.</summary>
    public static IReadOnlyCollection<IEncounter> All => all.Values;

    /// <summary>Returns the rules of a kind.</summary>
    public static IEncounter Of(EncounterKind kind)
        => all[kind];
}
