using Microsoft.Xna.Framework;
using Monocle;

namespace Celeste.Mod.ITJBingo;

public class OuiJournalPlants : OuiJournalPage {
    private Table table;
    private List<Plants> plantList;

    public OuiJournalPlants(OuiJournal journal, List<Plants> plants) : base(journal) {
        PageTexture = "page";
        plantList = plants;
        table = new Table().AddColumn(new TextCell("RECORDS:\nDISTINCT PLANTS", new Vector2(1f, 0.5f), 0.7f, TextColor, 300f, false));
        for (int i = 0; i < 3; i++) {
            table.AddColumn(new TextCell(Dialog.Clean("journal_mode_" + (AreaMode) i, null), TextJustify, 0.6f, TextColor, 240f, false));
        }
        bool[] array = new bool[] { true, true, true };
        int[] array2 = new int[3];
        foreach (AreaStats areaStats in SaveData.Instance.Areas_Safe) {
            AreaData areaData = AreaData.Get(areaStats.ID_Safe);
            bool interlude_Safe = areaData.Interlude_Safe;
            if (!interlude_Safe) {
                bool flag = areaData.ID > SaveData.Instance.UnlockedAreas_Safe;
                if (flag) {
                    array[0] = array[1] = array[2] = false;
                    break;
                }
                Row row = table.AddRow();
                row.Add(new TextCell(Dialog.Clean(areaData.Name, null), new Vector2(1f, 0.5f), 0.6f, TextColor, 0f, false));
                for (int j = 0; j < 3; j++) {
                    int num = CountPlants(areaStats.SID, j);
                    bool flag2 = num > 0;
                    if (areaStats.LevelSet == Progression.ITJ_LEVEL_SET && (areaStats.SID.EndsWith('3') || (areaStats.SID.EndsWith('4') && j != 2))) {
                        row.Add(new TextCell("-", TextJustify, 0.5f, TextColor, 0f, false));
                    } else if (flag2) {
                        row.Add(new TextCell(Dialog.Deaths(num), TextJustify, 0.5f, TextColor, 0f, false));
                        array2[j] += num;
                    } else {
                        row.Add(new IconCell("dot", 0f));
                        array[j] = false;
                    }
                }

            }
        }

        table.AddRow();
        Row totalsRow = table.AddRow().Add(new TextCell("TOTALS", new Vector2(1f, 0.5f), 0.7f, TextColor, 0f, false));
        for (int j = 0; j < 3; j++)
            totalsRow.Add(new TextCell(array2[j].ToString(), TextJustify, 0.6f, TextColor, 0f, false));

        bool flag4 = array[0] || array[1] || array[2];
        if (flag4) {
            table.AddRow();
            Row row2 = table.AddRow();
            row2.Add(new TextCell(Dialog.Clean("journal_totals", null), new Vector2(1f, 0.5f), 0.7f, TextColor, 0f, false));
            for (int k = 0; k < 3; k++) {
                row2.Add(new TextCell(Dialog.Deaths(array2[k]), TextJustify, 0.6f, TextColor, 0f, false));
            }
            bool flag5 = array[0] && array[1] && array[2];
            if (flag5) {
                TextCell textCell = new TextCell(Dialog.Deaths(array2[0] + array2[1] + array2[2]), TextJustify, 0.6f, TextColor, 0f, false);
                textCell.SpreadOverColumns = 3;
                table.AddRow().Add(new TextCell(Dialog.Clean("journal_grandtotal", null), new Vector2(1f, 0.5f), 0.7f, TextColor, 0f, false)).Add(textCell);
            }
        }
    }

    private int CountPlants(string stage, int mode) {
        int plantCount = 0;
        foreach (Plants b in plantList)
            if (b.areaSID == stage && b.areaMode == mode)
                plantCount++;
        return plantCount;
    }

    public override void Redraw(VirtualRenderTarget buffer) {
        base.Redraw(buffer);
        Draw.SpriteBatch.Begin();
        table.Render(new Vector2(60f, 20f));
        GFX.Game["ITJBingo/Bitey00"].DrawCentered(new Vector2(1250f, 810f), Color.White * 0.7f, 1f, 0.2f);
        Draw.SpriteBatch.End();
    }

    public static void Load() {
        Everest.Events.Journal.OnEnter += PlantJournal;
    }

    public static void Unload() {
        Everest.Events.Journal.OnEnter -= PlantJournal;
    }

    public static void PlantJournal(OuiJournal journal, Oui from) {
        if (!ITJBingoModule.Settings.Enabled)
            return;
        int newIndex = 2;
        foreach (OuiJournalPage page in journal.Pages) {
            if (page.PageIndex >= newIndex)
                page.PageIndex++;
        }
        OuiJournalPlants newPage = new OuiJournalPlants(journal, ITJBingoModule.SaveData.PlantsList);
        newPage.PageIndex = newIndex;
        journal.Pages.Insert(newIndex, newPage);
    }
}
