using System.Reflection;

namespace Celeste.Mod.ITJBingo;

public class ITJBingoModule : EverestModule {
    public static ITJBingoModule Instance = null!;
    public ITJBingoModule() {
        Instance = this;
    }

    public override Type SettingsType => typeof(ITJBingoSettings);
    public override Type SaveDataType => typeof(ITJBingoSaveData);
    public static ITJBingoSettings Settings => (ITJBingoSettings) Instance._Settings;
    public static ITJBingoSaveData SaveData => (ITJBingoSaveData) Instance._SaveData;
    public static Level? CurrentLevel;

    public override void Load() {
        OuiJournalComfs.Load();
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

        // ITJ always on top of the Mod Options
        string? modPath = Path.GetFileName(Instance.Metadata.PathArchive);
        if ((modPath?.Length ?? 0) == 0) {
            modPath = Path.GetFileName(Instance.Metadata.PathDirectory);
        }
        if (Settings.FirstInModOptionsMenu && (modPath?.Length ?? 0) > 0) {
            FieldInfo? orderField = typeof(Everest.Loader).GetField("_ModOptionsOrder", BindingFlags.NonPublic | BindingFlags.Static);
            List<string> modOptionsOrder = (List<string>?) orderField?.GetValue(null) ?? [];
            modOptionsOrder.Remove(modPath ?? "");
            if (!modOptionsOrder.Contains("Everest")) {
                modOptionsOrder.Insert(0, "Everest");
            }
            modOptionsOrder.Insert(0, modPath ?? "");
            orderField?.SetValue(null, modOptionsOrder);
        }
    }

    public override void Unload() {
        OuiJournalComfs.Unload();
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

