using Microsoft.Xna.Framework;
using Monocle;
using MonoMod.Cil;

namespace Celeste.Mod.ITJBingo;

public static class Counting {
    public static void Load() {
        On.Celeste.GameplayStats.Render += ShowBerries;
        IL.Celeste.OuiChapterPanel.DrawCheckpoint += CustomDrawCheckpoint;
    }

    public static void Unload() {
        On.Celeste.GameplayStats.Render -= ShowBerries;
        IL.Celeste.OuiChapterPanel.DrawCheckpoint -= CustomDrawCheckpoint;
    }

    public static void CreateDisplayEntities() {
        if (ITJBingoModule.CurrentLevel == null) return;

        ITJBingoModule.CurrentLevel.Entities.FindFirst<TotalStrawberriesDisplay>()?.RemoveSelf();
        ITJBingoModule.CurrentLevel.Add(new TotalCollectableDisplay(96f + 0 * 78f, CheckBerries, 0, GFX.Gui["collectables/strawberry"]));
        ITJBingoModule.CurrentLevel.Add(new TotalCollectableDisplay(96f + 1 * 78f, CheckWingedBerries, 0, GFX.Game["ITJBingo/wings02"]));
        ITJBingoModule.CurrentLevel.Add(new TotalCollectableDisplay(96f + 2 * 78f, CheckSeedBerries, 0, GFX.Game["ITJBingo/seed00"]));
        ITJBingoModule.CurrentLevel.Add(new TotalCollectableDisplay(96f + 3 * 78f, CheckCassettes, 1, GFX.Gui["collectables/cassette"]));
        ITJBingoModule.CurrentLevel.Add(new TotalCollectableDisplay(96f + 4 * 78f, CheckBlueHearts, 1, GFX.Gui["collectables/heartgem/0/spin00"]));
        ITJBingoModule.CurrentLevel.Add(new TotalCollectableDisplay(96f + 5 * 78f, CheckRedHearts, 1, GFX.Gui["collectables/heartgem/1/spin00"]));
        ITJBingoModule.CurrentLevel.Add(new TotalCollectableDisplay(96f + 6 * 78f, CheckYellowHearts, 1, GFX.Gui["collectables/heartgem/2/spin00"]));
        ITJBingoModule.CurrentLevel.Add(new TotalCollectableDisplay(96f + 7 * 78f, CheckPiranhaPlants, 0, GFX.Game["ITJBingo/Bitey00"]));
        ITJBingoModule.CurrentLevel.Add(new TotalCollectableDisplay(96f + 8 * 78f, CheckBinoculars, 2, GFX.Game["ITJBingo/lookout05"]));
        ITJBingoModule.CurrentLevel.Add(new TotalCollectableDisplay(96f + 9 * 78f, CheckComfs, 2, GFX.Game["ITJBingo/duck"]));
        ITJBingoModule.CurrentLevel.Add(new TotalCollectableDisplay(96f + 10 * 78f, CheckPots, 2, GFX.Game["ITJBingo/breakpotidle"]));

        // BingoModule.CurrentLevel.Add(new TotalCollectableDisplay(96f + 8 * 78f, CheckSeekersHit, 0, GFX.Game["predator61"]));
        // BingoModule.CurrentLevel.Add(new TotalCollectableDisplay(96f + 9 * 78f, CheckOshiroHits, 0, GFX.Game["boss35"]));
        // BingoModule.CurrentLevel.Add(new TotalCollectableDisplay(96f + 10 * 78f, CheckSnowballHits, 0, GFX.Game["snowball00"]));
        // BingoModule.CurrentLevel.Add(new TotalCollectableDisplay(96f + 11 * 78f, CheckKeys, 0, GFX.Game["key00"]));
    }

    public static void DestroyDisplayEntities() {
        if (ITJBingoModule.CurrentLevel == null) return;

        List<Entity> entities = ITJBingoModule.CurrentLevel.Tracker.GetEntities<TotalCollectableDisplay>();
        foreach (Entity entity in entities) {
            ITJBingoModule.CurrentLevel.Remove(entity);
        }
        ITJBingoModule.CurrentLevel.Add(ITJBingoModule.CurrentLevel.strawberriesDisplay);
    }

    private static int CheckBerries() {
        return SaveData.Instance.TotalStrawberries;
    }

    private static int CheckWingedBerries() {
        return ITJBingoModule.SaveData.WingedBerries;
    }

    private static int CheckSeedBerries() {
        return ITJBingoModule.SaveData.SeededBerries;
    }

    private static int CheckCassettes() {
        List<AreaStats> areas = SaveData.Instance.Areas_Safe;
        int cassetteCount = 0;
        foreach (AreaStats myArea in areas)
            if (myArea.Cassette)
                cassetteCount++;
        return cassetteCount;
    }

    private static int CheckBlueHearts() {
        List<AreaStats> areas = SaveData.Instance.Areas_Safe;
        int blueHeartCount = 0;
        foreach (AreaStats myArea in areas)
            if (myArea.Modes[(int) AreaMode.Normal].HeartGem)
                blueHeartCount++;
        return blueHeartCount;
    }

    private static int CheckRedHearts() {
        List<AreaStats> areas = SaveData.Instance.Areas_Safe;
        int redHeartCount = 0;
        foreach (AreaStats myArea in areas)
            if (myArea.Modes[(int) AreaMode.BSide].HeartGem)
                redHeartCount++;
        return redHeartCount;
    }

    private static int CheckYellowHearts() {
        List<AreaStats> areas = SaveData.Instance.Areas_Safe;
        int yellowHeartCount = 0;
        foreach (AreaStats myArea in areas)
            if (myArea.Modes[(int) AreaMode.CSide].HeartGem)
                yellowHeartCount++;
        return yellowHeartCount;
    }

    private static int CheckPiranhaPlants() {
        return ITJBingoModule.SaveData.PlantsHit;
    }

    private static int CheckBinoculars() {
        return ITJBingoModule.SaveData.BinocularsList.Count;
    }

    private static int CheckComfs() {
        return ITJBingoModule.SaveData.ComfsList.Count;
    }

    private static int CheckPots() {
        return ITJBingoModule.SaveData.PotsSmashed;
    }

#pragma warning disable CL0003
    public static void ShowBerries(On.Celeste.GameplayStats.orig_Render render, GameplayStats stats) {
        bool flag = stats.DrawLerp <= 0f;
        if (!flag) {
            float num = Ease.CubeOut(stats.DrawLerp);
            Level level = stats.Scene as Level;
            AreaKey area = level.Session.Area;
            AreaModeStats areaModeStats = SaveData.Instance.Areas_Safe[area.ID].Modes[(int) area.Mode];
            bool flag2 = areaModeStats.Completed || SaveData.Instance.CheatMode || SaveData.Instance.DebugMode || ITJBingoModule.Settings.Enabled;
            if (flag2) {
                ModeProperties modeProperties = AreaData.Get(area).Mode[(int) area.Mode];
                int totalStrawberries = modeProperties.TotalStrawberries;
                int ownedBerries = 0;
                int num2 = 32;
                int num3 = (totalStrawberries - 1) * num2;
                int num4 = (totalStrawberries > 0 && modeProperties.Checkpoints != null) ? (modeProperties.Checkpoints.Length * num2) : 0;
                Vector2 vector = new Vector2((1920 - num3 - num4) / 2, 1016f + (1f - num) * 80f);
                bool flag3 = totalStrawberries > 0;
                if (flag3) {
                    int num5 = (modeProperties.Checkpoints == null) ? 1 : (modeProperties.Checkpoints.Length + 1);
                    for (int i = 0; i < num5; i++) {
                        int num6 = (i == 0) ? modeProperties.StartStrawberries : modeProperties.Checkpoints[i - 1].Strawberries;
                        for (int j = 0; j < num6; j++) {
                            EntityData entityData = modeProperties.StrawberriesByCheckpoint[i, j];
                            bool flag4 = entityData == null;
                            if (!flag4) {
                                bool flag5 = false;
                                foreach (EntityID entityID in level.Session.Strawberries) {
                                    bool flag6 = entityData.ID == entityID.ID && entityData.Level.Name == entityID.Level;
                                    if (flag6) {
                                        flag5 = true;
                                    }
                                }
                                MTexture mtexture = GFX.Gui["dot"];
                                bool flag7 = flag5;
                                if (flag7) {
                                    ownedBerries++;
                                    bool flag8 = area.Mode == AreaMode.CSide;
                                    if (flag8) {
                                        mtexture.DrawOutlineCentered(vector, Calc.HexToColor("f2ff30"), 1.5f);
                                    } else {
                                        mtexture.DrawOutlineCentered(vector, Calc.HexToColor("ff3040"), 1.5f);

                                    }
                                } else {
                                    bool flag9 = false;
                                    foreach (EntityID entityID2 in areaModeStats.Strawberries) {
                                        bool flag10 = entityData.ID == entityID2.ID && entityData.Level.Name == entityID2.Level;
                                        if (flag10) {
                                            flag9 = true;
                                        }
                                    }
                                    bool flag11 = flag9;
                                    if (flag11) {
                                        mtexture.DrawOutlineCentered(vector, Calc.HexToColor("4193ff"), 1f);
                                        ownedBerries++;
                                    } else {
                                        Draw.Rect(vector.X - mtexture.ClipRect.Width * 0.5f, vector.Y - 4f, mtexture.ClipRect.Width, 8f, Color.DarkGray);
                                    }
                                }
                                vector.X += num2;
                            }
                        }
                        bool flag12 = modeProperties.Checkpoints != null && i < modeProperties.Checkpoints.Length;
                        if (flag12) {
                            Draw.Rect(vector.X - 3f, vector.Y - 16f, 6f, 32f, Color.DarkGray);
                            vector.X += num2;
                        }
                    }
                    if (SaveData.Instance.CurrentSession.Area.ID == 1)
                        foreach (EntityID berry in SaveData.Instance.Areas_Safe[1].Modes[0].Strawberries)
                            if (berry.ToString() == "end:4")
                                ownedBerries++;
                    if (ITJBingoModule.Settings.Enabled)
                        ActiveFont.DrawOutline(ownedBerries.ToString(), new Vector2(1920f / 2, 1053f + (1f - num) * 80f), new Vector2(0.5f, 0.5f), new Vector2(.7f, .7f), Color.White, 1.5f, Color.Black);
                }

            }
        }
    }
#pragma warning restore

    private static void CustomDrawCheckpoint(ILContext il) {
        ILCursor cursor = new ILCursor(il);

        if (cursor.TryGotoNext(MoveType.After, instr => instr.MatchLdfld<SaveData>("DebugMode")))
            cursor.EmitDelegate(CheckDrawCheckpoint);
    }

    private static bool CheckDrawCheckpoint(bool a) {
        return ITJBingoModule.Settings.Enabled || a;
    }
}
