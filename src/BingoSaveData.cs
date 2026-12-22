namespace Celeste.Mod.ITJBingo;

public class ITJBingoSaveData : EverestModuleSaveData {
    public ProgressionType CustomProgression = ProgressionType.None;
    public int PlantsHit = 0;
    public int PotsSmashed = 0;
    public int WingedBerries = 0;
    public int SeededBerries = 0;
    public string SkipUsed = "";
    public List<Binoculars> BinocularsList = new List<Binoculars>();
    public List<Plants> PlantsList = new List<Plants>();
    public List<Comfs> ComfsList = new List<Comfs>();
    public HashSet<string> ClearedAreas = new HashSet<string>();
    public HashSet<string> EnteredAreas = new HashSet<string>(); //need to implement filling this
}

public class Binoculars {
    public string areaSID = null!;
    public int areaMode = -1;
    public string binoKey = null!;

    public Binoculars() { }

    public Binoculars(AreaKey lv, EntityID binoID) {
        areaSID = lv.SID;
        areaMode = (int) lv.Mode;
        binoKey = binoID.Key;
    }

    public bool Equal(AreaKey lv, EntityID binoID) {
        return areaSID == lv.SID
            && areaMode == (int) lv.Mode
            && binoKey == binoID.Key;
    }
}

public class Plants {
    public string areaSID = null!;
    public int areaMode = -1;
    public string plantKey = null!;

    public Plants() { }

    public Plants(AreaKey lv, EntityID plantID) {
        areaSID = lv.SID;
        areaMode = (int) lv.Mode;
        plantKey = plantID.Key;
    }

    public bool Equal(AreaKey lv, EntityID plantID) {
        return areaSID == lv.SID
            && areaMode == (int) lv.Mode
            && plantKey == plantID.Key;
    }
}

public class Comfs {
    public string areaSID = null!;
    public int areaMode = -1;
    public string triggerKey = null!;

    public Comfs() { }

    public Comfs(AreaKey lv, EntityID triggerID) {
        areaSID = lv.SID;
        areaMode = (int) lv.Mode;
        triggerKey = triggerID.Key;
    }

    public bool Equal(AreaKey lv, EntityID triggerID) {
        return areaSID == lv.SID
            && areaMode == (int) lv.Mode
            && triggerKey == triggerID.Key;
    }
}
