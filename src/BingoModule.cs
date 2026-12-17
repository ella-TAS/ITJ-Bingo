using Celeste.Mod.Core;

namespace Celeste.Mod.ITJBingo;

public class BingoModule : EverestModule {
    public static BingoModule Instance = null!;
    public BingoModule() {
        Instance = this;
    }

    public override Type SettingsType => typeof(BingoSettings);
    public override Type SaveDataType => typeof(BingoSaveData);
    public static BingoSettings Settings => (BingoSettings) Instance._Settings;
    public static BingoSaveData SaveData => (BingoSaveData) Instance._SaveData;
    public static Level? CurrentLevel;

    public override void Load() {
        OuiJournalBinoculars.Load();
        OuiJournalPlants.Load();
        ProloguePause.Load();
        Counting.Load();
        Archie.Load();
        Variants.Load();
        ExtraCounters.Load();
        Progression.Load();

        Everest.Events.Level.OnLoadLevel += LoadLevel;
        On.Celeste.Level.UnloadLevel += UnloadLevel;

#if DEBUG
        Logger.SetLogLevel("ITJBingo", LogLevel.Debug);
#else
        Logger.SetLogLevel("ITJBingo", LogLevel.Info);
#endif
    }

    public override void Unload() {
        OuiJournalBinoculars.Unload();
        OuiJournalPlants.Unload();
        ProloguePause.Unload();
        Counting.Unload();
        Archie.Unload();
        Variants.Unload();
        ExtraCounters.Unload();
        Progression.Unload();

        Everest.Events.Level.OnLoadLevel -= LoadLevel;
        On.Celeste.Level.UnloadLevel -= UnloadLevel;
    }

    public static void LevelSetup() {
        if (CurrentLevel == null) {
            return;
        }

        if (CurrentLevel.Tracker.GetEntity<TotalCollectableDisplay>() == null) {
            Counting.CreateDisplayEntities();
        }
        if (CurrentLevel.Tracker.GetEntity<GrablessDisplay>() == null) {
            CurrentLevel.Add(new GrablessDisplay());
        }
    }

    public static void LevelTeardown() {
        if (CurrentLevel == null) {
            return;
        }

        Counting.DestroyDisplayEntities();
        CurrentLevel.Tracker.GetEntity<GrablessDisplay>()?.RemoveSelf();
    }

    private static void LoadLevel(Level level, Player.IntroTypes playerIntro, bool isFromLoader) {
        CurrentLevel = level;

        if (Settings.Enabled) {
            LevelSetup();
            global::Celeste.SaveData.Instance.VariantMode = true;
            if (SaveData.CustomProgression != ProgressionType.None)
                global::Celeste.SaveData.Instance.AssistMode = false;
        }
    }

    private static void UnloadLevel(On.Celeste.Level.orig_UnloadLevel orig, Level level) {
        orig(level);
        CurrentLevel = null;
    }
}
