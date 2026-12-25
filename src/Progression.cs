using Celeste.Mod.Core;
using FMOD.Studio;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Monocle;
using MonoMod.RuntimeDetour;
using MonoMod.Utils;
using System.Reflection;

namespace Celeste.Mod.ITJBingo;

public static class Progression {
    public const string ITJ_LEVEL_SET = "Into The Jungle";
    public const string ITJ_LEVEL0 = "Into The Jungle/ch0";
    public const string ITJ_LEVEL1 = "Into The Jungle/ch1";
    public const string ITJ_LEVEL2 = "Into The Jungle/ch2";
    public const string ITJ_LEVEL3 = "Into The Jungle/ch3";
    public const string ITJ_LEVEL4 = "Into The Jungle/ch4";
    public const string ITJ_LEVEL5 = "Into The Jungle/ch5";

    public static bool IsAssistSkipping = false; // HACK HACK HACK HACK
    private static Hook? ModeSetterHook, ModeGetterHook;

    public static void Load() {
        On.Celeste.SaveData.StartSession += RegisterEnteringChapter;
        On.Celeste.SaveData.RegisterCompletion += CustomLevelUnlock;
        On.Celeste.OuiChapterSelect.Update += CustomAssistEnable;
        On.Celeste.OuiChapterSelectIcon.AssistModeUnlock += CustomAssist;
        On.Celeste.Audio.Play_string += Audio_Play_string;
        On.Celeste.OuiChapterSelectIcon.Render += CustomIconRender;
        On.Celeste.OuiFileSelectSlot.OnNewGameSelected += AssignFileProgression;
        On.Celeste.OuiFileSelectSlot.Render += ShowBingoIcon;
        On.Celeste.OuiChapterPanel.Reset += CustomModeUnlock;
        On.Celeste.OuiChapterPanel.IsStart += DontAlwaysAdvance;
        On.Celeste.OuiFileSelectSlot.CreateButtons += SelectITJAndAddProgressionButton;

        ModeSetterHook = new Hook(
            typeof(OuiChapterPanel).GetProperty("option", BindingFlags.Instance | BindingFlags.NonPublic).GetSetMethod(true),
            new Action<Action<OuiChapterPanel, int>, OuiChapterPanel, int>(SetModeCorrectly)
        );
        ModeGetterHook = new Hook(
            typeof(OuiChapterPanel).GetProperty("option", BindingFlags.Instance | BindingFlags.NonPublic).GetGetMethod(true),
            new Func<Func<OuiChapterPanel, int>, OuiChapterPanel, int>(GetModeCorrectly)
        );
    }

    public static void Unload() {
        On.Celeste.SaveData.StartSession -= RegisterEnteringChapter;
        On.Celeste.SaveData.RegisterCompletion -= CustomLevelUnlock;
        On.Celeste.OuiChapterSelect.Update -= CustomAssistEnable;
        On.Celeste.OuiChapterSelectIcon.AssistModeUnlock -= CustomAssist;
        On.Celeste.Audio.Play_string -= Audio_Play_string;
        On.Celeste.OuiChapterSelectIcon.Render -= CustomIconRender;
        On.Celeste.OuiFileSelectSlot.OnNewGameSelected -= AssignFileProgression;
        On.Celeste.OuiFileSelectSlot.Render -= ShowBingoIcon;
        On.Celeste.OuiChapterPanel.Reset -= CustomModeUnlock;
        On.Celeste.OuiChapterPanel.IsStart -= DontAlwaysAdvance;
        On.Celeste.OuiFileSelectSlot.CreateButtons -= SelectITJAndAddProgressionButton;

        ModeSetterHook?.Dispose();
        ModeSetterHook = null;
        ModeGetterHook?.Dispose();
        ModeGetterHook = null;
    }

    private static void SetModeCorrectly(Action<OuiChapterPanel, int> orig, OuiChapterPanel self, int option) {
        if (ITJBingoModule.SaveData.CustomProgression == ProgressionType.None || !self.selectingMode) {
            orig(self, option);
            return;
        }

        List<OuiChapterPanel.Option> modes = self.modes;
        OuiChapterPanel.Option mode = modes[option];
        string id = mode.ID;
        self.Area.Mode = id switch {
            "A" => AreaMode.Normal,
            "B" => AreaMode.BSide,
            "C" => AreaMode.CSide,
            _ => throw new Exception("what in the name of the lord did you do to OuiChapterPanel"),
        };
    }

    private static int GetModeCorrectly(Func<OuiChapterPanel, int> orig, OuiChapterPanel self) {
        if (ITJBingoModule.SaveData.CustomProgression == ProgressionType.None || !self.selectingMode) {
            return orig(self);
        }

        string search = self.Area.Mode switch {
            AreaMode.Normal => "A",
            AreaMode.BSide => "B",
            AreaMode.CSide => "C",
            _ => throw new Exception("what in the name of the lord did you do to AreaMode"),
        };
        List<OuiChapterPanel.Option> modes = self.modes;
        for (int i = 0; i < modes.Count; i++) {
            string id = modes[i].ID;
            if (id == search) {
                return i;
            }
        }
        // probably you debugged to something which was not unlocked. don't crash
        return 0;
    }

    private static bool DontAlwaysAdvance(On.Celeste.OuiChapterPanel.orig_IsStart orig, OuiChapterPanel self, Overworld overworld, Overworld.StartMode start) {
        if (SaveData.Instance != null && SaveData.Instance.CurrentSession != null && start == Overworld.StartMode.AreaComplete && ITJBingoModule.SaveData.CustomProgression != ProgressionType.None && SaveData.Instance.LevelSet == ITJ_LEVEL_SET) {
            int next = SaveData.Instance.CurrentSession.Area.ID + 1;
            if (AreaData.Areas.Count <= next) {
                return orig(self, overworld, start);
            }

            Dictionary<string, ChapterStatus> chstat = ChapterStatuses();
            string nextlvl = AreaData.Areas[next].SID;
            if (chstat.TryGetValue(nextlvl, out ChapterStatus? value) && (value.Icon == ChapterIconStatus.Hidden || value.Icon == ChapterIconStatus.Skippable)) {
                start = Overworld.StartMode.AreaQuit;
            }
        }
        return orig(self, overworld, start);
    }

    private static void ShowBingoIcon(On.Celeste.OuiFileSelectSlot.orig_Render orig, OuiFileSelectSlot self) {
        if (self.SaveData != null && self.SaveData.HasFlag("ITJBINGO")) {
            MTexture archie = GFX.Game["ITJBingo/ARCHIE"];
            float ease = Ease.CubeInOut(self.highlightEase);
            archie.Draw(self.Position + new Vector2(0, -10f) + new Vector2(-800f, 0f) * ease, new Vector2(), Color.White, 0.25f, 0f, SpriteEffects.None);
            self.AssistModeEnabled = false;
            self.VariantModeEnabled = false;
        }
        orig(self);
    }

    private static void SelectITJAndAddProgressionButton(On.Celeste.OuiFileSelectSlot.orig_CreateButtons orig, OuiFileSelectSlot self) {
        string defaultBefore = CoreModule.Settings.DefaultStartingLevelSet;
        if (ITJBingoModule.Settings.Enabled) {
            CoreModule.Settings.DefaultStartingLevelSet = ITJ_LEVEL_SET;
        }

        orig(self);

        if (ITJBingoModule.Settings.Enabled) {
            CoreModule.Settings.DefaultStartingLevelSet = defaultBefore;

            if (!self.Exists) {
                self.buttons.Add(new OuiFileSelectSlotProgressionPicker(self));
            }
        }
    }

    private static void AssignFileProgression(On.Celeste.OuiFileSelectSlot.orig_OnNewGameSelected orig, OuiFileSelectSlot self) {
        orig(self);
        if (ITJBingoModule.Settings.Enabled && SaveData.Instance.LastArea_Safe.LevelSet == ITJ_LEVEL_SET) {
            OuiFileSelectSlotProgressionPicker? progressionPicker = self.buttons.FirstOrDefault(b => b is OuiFileSelectSlotProgressionPicker) as OuiFileSelectSlotProgressionPicker;
            ITJBingoModule.SaveData.CustomProgression = progressionPicker?.Progression ?? ITJBingoModule.Settings.DefaultProgression;
            SaveData.Instance.SetFlag("ITJBINGO");
            if (ITJBingoModule.SaveData.CustomProgression == ProgressionType.CheatMode) {
                SaveData.Instance.CheatMode = true;
            }
        }
    }

    private static void CustomIconRender(On.Celeste.OuiChapterSelectIcon.orig_Render orig, OuiChapterSelectIcon self) {
        if (SaveData.Instance == null) {
            orig(self);
        } else {
            int origUnlock = SaveData.Instance.UnlockedAreas_Safe;
            if (ITJBingoModule.Settings.Enabled && ITJBingoModule.SaveData.CustomProgression != ProgressionType.None) {
                SaveData.Instance.UnlockedAreas_Safe = self.Area;
            }
            orig(self);
            SaveData.Instance.UnlockedAreas_Safe = origUnlock;
        }
    }

    public static void RegisterEnteringChapter(On.Celeste.SaveData.orig_StartSession startSession, SaveData saveData, Session session) {
        if (session.Area.LevelSet == ITJ_LEVEL_SET) {
            ITJBingoModule.SaveData.EnteredAreas.Add(session.Area.SID);
        }

        startSession(saveData, session);
    }

    public static void CustomLevelUnlock(On.Celeste.SaveData.orig_RegisterCompletion register, SaveData saveData, Session session) {
        if (session.Area.LevelSet == ITJ_LEVEL_SET) {
            ITJBingoModule.SaveData.ClearedAreas.Add(session.Area.SID);
        }
        register(saveData, session);
    }

    public static void CustomAssistEnable(On.Celeste.OuiChapterSelect.orig_Update update, OuiChapterSelect select) {
        if (SaveData.Instance == null || select == null || !ITJBingoModule.Settings.Enabled || ITJBingoModule.SaveData.CustomProgression == ProgressionType.None || AreaData.Areas[select.area].LevelSet != ITJ_LEVEL_SET) {
            update(select);
            return;
        }

        List<OuiChapterSelectIcon> c = select.icons;
        int b = select.area;
        if (IsAssistSkipping) {
            update(select);
            return;
        }

        bool menuLeft = false;
        bool menuRight = false;
        int newArea = -1;
        int bestUnlocked = -1;
        SaveData.Instance.AssistMode = false;

        bool specialHide = (Engine.Scene as Overworld)!.Current is not OuiChapterSelect;

        Dictionary<string, ChapterStatus> statuses = ChapterStatuses();
        for (int i = 0; i <= 5; i++) {
            string sid = ITJ_LEVEL_SET + "/ch" + i;
            int areaId = AreaData.Get(sid).ID;

            switch (statuses[sid].Icon) {
            case ChapterIconStatus.Hidden:
                if (!c[areaId].IsHidden) {
                    c[areaId].Hide();
                }
                break;
            case ChapterIconStatus.Skippable:
                if (c[areaId].IsHidden && !specialHide) {
                    c[areaId].Show();
                }
                bestUnlocked = areaId;
                c[areaId].New = false;
                c[areaId].AssistModeUnlockable = true;
                SaveData.Instance.AssistMode = true;
                break;
            case ChapterIconStatus.Excited:
                if (c[areaId].IsHidden && !specialHide) {
                    c[areaId].Show();
                }
                bestUnlocked = areaId;
                c[areaId].New = true;
                c[areaId].AssistModeUnlockable = false;
                break;
            case ChapterIconStatus.Shown:
                if (c[areaId].IsHidden && !specialHide) {
                    c[areaId].Show();
                }
                bestUnlocked = areaId;
                c[areaId].New = false;
                c[areaId].AssistModeUnlockable = false;
                break;
            }
        }

        SaveData.Instance.UnlockedAreas_Safe = bestUnlocked;

        bool disable = select.disableInput;
        bool display = select.display;
        float delay = select.inputDelay;

        if (select.Focused && display && !disable && delay <= Engine.DeltaTime) {
            if (Input.MenuLeft.Pressed) {
                for (int i = b - 1; i >= 0; i--) {
                    AreaData area = AreaData.Areas[i];
                    if (area.LevelSet != ITJ_LEVEL_SET) break;

                    if (statuses[area.SID].Icon != ChapterIconStatus.Hidden) {
                        menuLeft = true;
                        newArea = area.ID;
                        Audio.Play("event:/ui/world_map/icon/roll_left");
                        break;
                    }
                }
            }
            if (Input.MenuRight.Pressed) {
                for (int i = b + 1; i < AreaData.Areas.Count; i++) {
                    AreaData area = AreaData.Areas[i];
                    if (area.LevelSet != ITJ_LEVEL_SET) break;

                    if (statuses[area.SID].Icon != ChapterIconStatus.Hidden) {
                        menuRight = true;
                        newArea = area.ID;
                        Audio.Play("event:/ui/world_map/icon/roll_right");
                        break;
                    }
                }
            }
        }

        bool saved = SaveData.Instance.AssistMode;
        update(select);
        SaveData.Instance.AssistMode = saved;



        if ((menuLeft || menuRight) && newArea >= 0) {
            c[newArea].Hovered(menuLeft ? -1 : 1);

            select.inputDelay = 0.15f;
            select.area = newArea;
            select.EaseCamera();

            select.Overworld.Maddy.Hide(true);
        }
    }

    public static void CustomAssist(On.Celeste.OuiChapterSelectIcon.orig_AssistModeUnlock unlock, OuiChapterSelectIcon icon, Action onComplete) {
        if (!ITJBingoModule.Settings.Enabled || ITJBingoModule.SaveData.CustomProgression == ProgressionType.None) {
            unlock(icon, onComplete);
            return;
        }

        Overworld? oui = Engine.Scene as Overworld;
        OuiChapterSelect? cselect = oui?.GetUI<OuiChapterSelect>();
        if (cselect == null) {
            unlock(icon, onComplete);
            return;
        }

        DynData<OuiChapterSelectIcon> dd = new DynData<OuiChapterSelectIcon>(icon);

        if (dd.Get<bool?>("attemptingSkip") ?? false) {
            dd.Set<bool?>("attemptingSkip", false);
            Audio.Play("cas_event:/ui/world_map/icon/assist_skip");
            SaveData.Instance.AssistMode = false;
            IsAssistSkipping = true;
            unlock(icon, () => {
                ITJBingoModule.SaveData.SkipUsed = AreaData.Areas[icon.Area].SID;
                ITJBingoModule.SaveData.EnteredAreas.Add(AreaData.Areas[icon.Area].SID);
                IsAssistSkipping = false;
                onComplete();
            });
            return;
        }

        dd.Set<bool?>("attemptingSkip", true);
        cselect.Focused = true;
        oui?.ShowInputUI = true;
    }

    private static EventInstance? Audio_Play_string(On.Celeste.Audio.orig_Play_string orig, string path) {
        if (SaveData.Instance == null || ITJBingoModule.SaveData.CustomProgression == ProgressionType.None || !ITJBingoModule.Settings.Enabled)
            return orig(path);
        if (path == "event:/ui/world_map/icon/assist_skip")
            return null;
        if (path == "cas_event:/ui/world_map/icon/assist_skip")
            return orig("event:/ui/world_map/icon/assist_skip");
        return orig(path);
    }

    private static void CustomModeUnlock(On.Celeste.OuiChapterPanel.orig_Reset orig, OuiChapterPanel self) {
        bool reveal = false;
        AreaMode? mode = null;
        bool origCheat = SaveData.Instance.CheatMode;
        if (ITJBingoModule.SaveData.CustomProgression != ProgressionType.None && SaveData.Instance.LevelSet == ITJ_LEVEL_SET) {
            SaveData.Instance.CheatMode = true;
            AreaStats? st = SaveData.Instance.CurrentSession_Safe?.OldStats;
            if (st != null) {
                reveal = !st.Cassette && SaveData.Instance.Areas_Safe[SaveData.Instance.LastArea_Safe.ID].Cassette;
                mode = SaveData.Instance.LastArea_Safe.Mode;
            }
        }
        orig(self);
        // invariant: all three tabs are present UNLESS reveal is true, in which case the bside is missing
        if (ITJBingoModule.SaveData.CustomProgression != ProgressionType.None && SaveData.Instance.LevelSet == ITJ_LEVEL_SET) {
            SaveData.Instance.CheatMode = origCheat;

            ChapterStatus status = ChapterStatuses()[SaveData.Instance.LastArea_Safe.SID];
            List<OuiChapterPanel.Option> modes = self.modes;
            if (modes.Count != 1) {
                if (!status.C) {
                    modes.RemoveAt(reveal ? 1 : 2);
                }
                if (!status.B) {
                    modes.RemoveAt(1);
                }
                if (!status.A) {
                    modes.RemoveAt(0);
                }
            }

            if (mode != null) {
                self.Area.Mode = mode.Value;
            } else {
                if (status.A) {
                    self.Area.Mode = AreaMode.Normal;
                } else if (status.B) {
                    self.Area.Mode = AreaMode.BSide;
                } else if (status.C) {
                    self.Area.Mode = AreaMode.CSide;
                } else {
                    throw new Exception("Programming error in BingoUI: progression unlocked a chapter without any modes");
                }
            }
        }
    }

    public static Dictionary<string, ChapterStatus> ChapterStatuses() {
        var result = new Dictionary<string, ChapterStatus>();
        result.Add(ITJ_LEVEL0, new ChapterStatus { Icon = ChapterIconStatus.Shown, A = true });
        bool cheat = SaveData.Instance.CheatMode || ITJBingoModule.SaveData.CustomProgression == ProgressionType.CheatMode;
        ChapterIconStatus defaultIcon = cheat ? ChapterIconStatus.Shown : ChapterIconStatus.Hidden;
        for (int i = 1; i <= 5; i++) {
            result.Add(ITJ_LEVEL_SET + "/ch" + i, new ChapterStatus { Icon = defaultIcon, A = true, B = i > 0 && (cheat || SaveData.Instance.GetLevelSetStatsFor(ITJ_LEVEL_SET).Areas[i].Cassette), C = i > 0 && (cheat || SaveData.Instance.UnlockedModes > 2) });
        }
        if (cheat) {
            return result;
        }

        HashSet<string> completed = ITJBingoModule.SaveData.ClearedAreas;
        foreach (string s in completed) {
            result[s].Icon = ChapterIconStatus.Shown;
        }
        string skippedTo = ITJBingoModule.SaveData.SkipUsed;

        switch (ITJBingoModule.SaveData.CustomProgression) {
        case ProgressionType.Standard:
            result[ITJ_LEVEL0].Icon = ChapterIconStatus.Excited;
            if (completed.Contains(ITJ_LEVEL0)) {
                result[ITJ_LEVEL0].Icon = ChapterIconStatus.Shown;
                result[ITJ_LEVEL1].Icon = ChapterIconStatus.Excited;
            }
            if (completed.Contains(ITJ_LEVEL1) || skippedTo == ITJ_LEVEL2) {
                result[ITJ_LEVEL1].Icon = ChapterIconStatus.Shown;
                result[ITJ_LEVEL2].Icon = ChapterIconStatus.Excited;
            }
            if (completed.Contains(ITJ_LEVEL2) || skippedTo == ITJ_LEVEL3) {
                result[ITJ_LEVEL2].Icon = ChapterIconStatus.Shown;
                result[ITJ_LEVEL3].Icon = ChapterIconStatus.Excited;
            }
            if (completed.Contains(ITJ_LEVEL3) || skippedTo == ITJ_LEVEL4) {
                result[ITJ_LEVEL3].Icon = ChapterIconStatus.Shown;
                result[ITJ_LEVEL4].Icon = ChapterIconStatus.Excited;
            }
            if (completed.Contains(ITJ_LEVEL4) || skippedTo == ITJ_LEVEL5) {
                result[ITJ_LEVEL4].Icon = ChapterIconStatus.Shown;
                result[ITJ_LEVEL5].Icon = ChapterIconStatus.Excited;
            }
            if (completed.Contains(ITJ_LEVEL5)) {
                result[ITJ_LEVEL5].Icon = ChapterIconStatus.Shown;
            }
            if (ITJBingoModule.SaveData.SkipUsed.Length == 0) {
                for (int i = 1; i <= 4; i++) {
                    if (result[ITJ_LEVEL_SET + "/ch" + i].Icon == ChapterIconStatus.Hidden) {
                        result[ITJ_LEVEL_SET + "/ch" + i].Icon = ChapterIconStatus.Skippable;
                        break;
                    }
                }
            }
            break;

        case ProgressionType.Banana:
            result[ITJ_LEVEL0].Icon = ChapterIconStatus.Excited;
            if (completed.Contains(ITJ_LEVEL0)) {
                result[ITJ_LEVEL0].Icon = ChapterIconStatus.Shown;
                result[ITJ_LEVEL1].Icon = ChapterIconStatus.Excited;
            }
            if (completed.Contains(ITJ_LEVEL1) || skippedTo == ITJ_LEVEL2) {
                result[ITJ_LEVEL1].Icon = ChapterIconStatus.Shown;
                result[ITJ_LEVEL2].Icon = ChapterIconStatus.Excited;
                result[ITJ_LEVEL4].Icon = ChapterIconStatus.Excited;
            }
            if (completed.Contains(ITJ_LEVEL2) || completed.Contains(ITJ_LEVEL4) || skippedTo == ITJ_LEVEL3) {
                result[ITJ_LEVEL2].Icon = ChapterIconStatus.Shown;
                result[ITJ_LEVEL4].Icon = ChapterIconStatus.Shown;
                result[ITJ_LEVEL3].Icon = ChapterIconStatus.Excited;
                result[ITJ_LEVEL5].Icon = ChapterIconStatus.Excited;
            }
            if (completed.Contains(ITJ_LEVEL3) || completed.Contains(ITJ_LEVEL5)) {
                result[ITJ_LEVEL3].Icon = ChapterIconStatus.Shown;
                result[ITJ_LEVEL5].Icon = ChapterIconStatus.Shown;
            }
            break;

        case ProgressionType.RockyRoad:
            List<AreaStats> ITJAreas = SaveData.Instance.GetLevelSetStatsFor(ITJ_LEVEL_SET).Areas;
            for (int chapter = 1; chapter <= 5; chapter++) {
                int column = chapter - 1;

                int next = ((column + 1) % 5) + 1;
                int prev = ((column - 1) % 5) + 1;

                string id = ITJAreas[chapter].SID;

                result[id].A = ITJAreas[chapter].Modes[1].Completed || ITJAreas[prev].Modes[0].Completed || ITJAreas[next].Modes[0].Completed;
                result[id].B = ITJAreas[chapter].Modes[0].Completed || ITJAreas[chapter].Modes[2].Completed || ITJAreas[prev].Modes[1].Completed || ITJAreas[next].Modes[1].Completed || ITJAreas[chapter].Cassette;
                result[id].C = ITJAreas[chapter].Modes[1].Completed || ITJAreas[prev].Modes[2].Completed || ITJAreas[next].Modes[2].Completed;
                result[id].Icon = result[id].A || result[id].B || result[id].C ? ChapterIconStatus.Shown : ChapterIconStatus.Hidden;
            }

            result[ITJ_LEVEL1].A = true;
            result[ITJ_LEVEL1].Icon = ChapterIconStatus.Shown;
            break;

        case ProgressionType.CheatMode:
            throw new InvalidOperationException("cheat mode should have been caught earlier");
        case ProgressionType.None:
            throw new InvalidOperationException("This function should not be called for vanilla progression");
        default:
            throw new InvalidOperationException("forgot a case");
        }

        return result;
    }
}

public class ChapterStatus {
    public ChapterIconStatus Icon;
    public bool A, B, C;
}

public enum ChapterIconStatus {
    Hidden,
    Skippable,
    Excited,
    Shown,
}
