using Microsoft.Xna.Framework;
using Monocle;
using System.Collections;

namespace Celeste.Mod.ITJBingo;

public class Archie : Entity {
    private const float CHAPTER_END_DELAY = 1.5f;

    public static void Load() {
        On.Celeste.LevelExit.ctor += SkipChapterComplete;
        On.Celeste.LevelExit.Routine += SHOWBINGO;
    }

    public static void Unload() {
        On.Celeste.LevelExit.ctor -= SkipChapterComplete;
        On.Celeste.LevelExit.Routine -= SHOWBINGO;
    }

    public Archie() : base() {
        Tag = Tags.Global | Tags.PauseUpdate | Tags.HUD | Tags.FrozenUpdate;
        //base.Depth = -1000000;
        Add(icon = new Image(GFX.Game["ITJBingo/ARCHIE"]));
        icon.Visible = true;
        Add(new Coroutine(Routine(), true) { UseRawDeltaTime = true });
    }

    private IEnumerator Routine() {
        icon.Visible = true;

        float opacity = 1f;

        yield return CHAPTER_END_DELAY;

        while (opacity > 0) {
            icon.SetColor(Color.White * opacity);
            opacity -= .05f;
            yield return null;
        }
        icon.Visible = false;
        RemoveSelf();

        yield break;
    }

    public override void Render() {
        icon.CenterOrigin();
        icon.Position = new Vector2(960f, 540f);
        base.Render();
    }

    private Image icon;

    private static IEnumerator SHOWBINGO(On.Celeste.LevelExit.orig_Routine orig, LevelExit exit) {
        LevelExit.Mode mode = exit.mode;
        if (!ITJBingoModule.Settings.Enabled || !ITJBingoModule.Settings.SkipChapterComplete || mode != LevelExit.Mode.CompletedInterlude || SaveData.Instance.CurrentSession.Area.ID == 0) {
            yield return new SwapImmediately(orig(exit));
        } else {
            exit.Add(new Archie());
            while (exit.timer < CHAPTER_END_DELAY) {
                yield return null;
            }
            yield return new SwapImmediately(orig(exit));
        }
    }

    private static void SkipChapterComplete(On.Celeste.LevelExit.orig_ctor orig, LevelExit self, LevelExit.Mode mode, Session session, HiresSnow snow) {
        if (ITJBingoModule.Settings.Enabled && ITJBingoModule.Settings.SkipChapterComplete && mode == LevelExit.Mode.Completed)
            mode = LevelExit.Mode.CompletedInterlude;
        orig(self, mode, session, snow);
    }
}
