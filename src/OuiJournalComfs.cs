using Microsoft.Xna.Framework;
using Monocle;

namespace Celeste.Mod.ITJBingo;

public class OuiJournalComfs : OuiJournalPage {
    private Table table;
    private List<Comfs> comfsList;

    private readonly int[] totals = [3, 4, 5, 3, 8];

    public OuiJournalComfs(OuiJournal journal, List<Comfs> comfs) : base(journal) {
        PageTexture = "page";
        comfsList = comfs;
        table = new Table().AddColumn(new TextCell("RECORDS:\nCOMFY SPOTS", new Vector2(1f, 0.5f), 0.7f, TextColor, 300f, false));
        table.AddColumn(new TextCell("A-Side", TextJustify, 0.6f, TextColor, 240f, false));
        table.AddColumn(new TextCell("Total", TextJustify, 0.6f, TextColor, 240f, false));

        foreach (AreaStats areaStats in SaveData.Instance.Areas_Safe) {
            AreaData areaData = AreaData.Get(areaStats.ID_Safe);

            if (areaData.ID > SaveData.Instance.UnlockedAreas_Safe) {
                break;
            }

            bool interlude = areaData.Interlude_Safe;
            if (!interlude) {
                int binosHere = CountComfs(areaData.SID);
                if (!int.TryParse(areaData.SID.Last().ToString(), out int chNum)) {
                    chNum = 1;
                }
                chNum--;

                Row row = table.AddRow();
                row.Add(new TextCell(Dialog.Clean(areaData.Name, null), new Vector2(1f, 0.5f), 0.6f, TextColor, 0f, false));
                row.Add(new TextCell(Dialog.Deaths(binosHere), TextJustify, 0.5f, TextColor, 0f, false));
                row.Add(new TextCell(Dialog.Deaths(totals[chNum]), TextJustify, 0.5f, TextColor, 0f, false));
            }
        }

        table.AddRow();
        Row totalsRow = table.AddRow().Add(new TextCell("TOTALS", new Vector2(1f, 0.5f), 0.7f, TextColor, 0f, false));
        totalsRow.Add(new TextCell(Dialog.Deaths(comfs.Count), TextJustify, 0.6f, TextColor, 0f, false));
        totalsRow.Add(new TextCell(Dialog.Deaths(totals.Sum()), TextJustify, 0.6f, TextColor, 0f, false));
    }

    private int CountComfs(string stage) {
        int comfCount = 0;
        foreach (Comfs c in comfsList)
            if (c.areaSID == stage)
                comfCount++;
        return comfCount;
    }

    public override void Redraw(VirtualRenderTarget buffer) {
        base.Redraw(buffer);
        Draw.SpriteBatch.Begin();
        table.Render(new Vector2(60f, 20f));
        GFX.Game["ITJBingo/duck"].DrawCentered(new Vector2(1250f, 810f), Color.White * 0.7f, 1f, 0.2f);
        Draw.SpriteBatch.End();
    }

    public static void Load() {
        Everest.Events.Journal.OnEnter += ComfJournal;
    }

    public static void Unload() {
        Everest.Events.Journal.OnEnter -= ComfJournal;
    }

    public static void ComfJournal(OuiJournal journal, Oui from) {
        if (!ITJBingoModule.Settings.Enabled)
            return;
        int newIndex = 2;
        foreach (OuiJournalPage page in journal.Pages) {
            if (page.PageIndex >= newIndex)
                page.PageIndex++;
        }
        OuiJournalComfs newPage = new OuiJournalComfs(journal, ITJBingoModule.SaveData.ComfsList);
        newPage.PageIndex = newIndex;
        journal.Pages.Insert(newIndex, newPage);
    }
}
