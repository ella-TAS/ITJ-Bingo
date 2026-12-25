namespace Celeste.Mod.ITJBingo;

public enum ProgressionType {
    None,
    Standard,
    Banana,
    CheatMode,
    RockyRoad,
}

public class ITJBingoSettings : EverestModuleSettings {
    private bool enabled = true;
    public bool Enabled {
        get => enabled;
        set {
            if (value && ITJBingoModule.CurrentLevel != null) {
                ITJBingoModule.LevelSetup();
            } else {
                ITJBingoModule.LevelTeardown(); enabled = value;
            }
        }
    }

    public ProgressionType DefaultProgression { get; set; } = ProgressionType.Standard;

    public bool PreventPrologueCutsceneSkips { get; set; } = true;

    public bool SkipChapterComplete { get; set; } = true;

    public bool HideVariantsExceptGrabless { get; set; } = true;

    [SettingSubText("Requires restart to apply")]
    public bool FirstInModOptionsMenu { get; set; } = true;

    // [SettingRange(0, 23)]
    // public int CoreCHearts { get; set; } = 23;
}
