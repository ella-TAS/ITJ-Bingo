namespace Celeste.Mod.ITJBingo;

public enum ProgressionType {
    None,
    Standard,
    Banana,
    CheatMode,
    RockyRoad,
}

public class BingoSettings : EverestModuleSettings {
    private bool enabled = true;
    public bool Enabled {
        get => enabled;
        set {
            if (value && BingoModule.CurrentLevel != null) {
                BingoModule.LevelSetup();
            } else {
                BingoModule.LevelTeardown(); enabled = value;
            }
        }
    }

    public ProgressionType CustomProgression { get; set; } = ProgressionType.Standard;

    public bool PreventPrologueCutsceneSkips { get; set; } = true;

    public bool SkipChapterComplete { get; set; } = true;

    public bool HideVariantsExceptGrabless { get; set; } = true;

    // [SettingRange(0, 23)]
    // public int CoreCHearts { get; set; } = 23;
}
