namespace Celeste.Mod.ITJBingo;

public static class ProloguePause {
    public static void Load() {
        On.Celeste.CutsceneEntity.Start += DisableProloguePause;
    }

    public static void Unload() {
        On.Celeste.CutsceneEntity.Start -= DisableProloguePause;
    }

    public static void DisableProloguePause(On.Celeste.CutsceneEntity.orig_Start onBegin, CutsceneEntity cutscene) {
        onBegin(cutscene);
        if (cutscene.Level.Session.Area.SID == Progression.ITJ_LEVEL0 && ITJBingoModule.Settings.Enabled && ITJBingoModule.Settings.PreventPrologueCutsceneSkips) {
            cutscene.Level.PauseLock = true;
        }
    }
}
