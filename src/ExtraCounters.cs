using Monocle;
using MonoMod.Utils;

namespace Celeste.Mod.ITJBingo;

public static class ExtraCounters {
    public static void Load() {
        On.Celeste.Lookout.Interact += CountBino;
        On.Celeste.PlayerCollider.Check += CountPlant;
        On.Celeste.Actor.MoveH += CountPotH;
        On.Celeste.Actor.MoveV += CountPotV;
        On.Monocle.Entity.Update += CountComf;
        On.Celeste.Strawberry.OnCollect += CountStrawberry;
    }

    public static void Unload() {
        On.Celeste.Lookout.Interact -= CountBino;
        On.Celeste.PlayerCollider.Check -= CountPlant;
        On.Celeste.Actor.MoveH -= CountPotH;
        On.Celeste.Actor.MoveV -= CountPotV;
        On.Monocle.Entity.Update -= CountComf;
        On.Celeste.Strawberry.OnCollect -= CountStrawberry;
    }

    private static void CountBino(On.Celeste.Lookout.orig_Interact orig, Lookout bino, Player player) {
        List<Binoculars> binos = ITJBingoModule.SaveData.BinocularsList;
        AreaKey area = bino.SceneAs<Level>().Session.Area;

        bool matchFound = false;
        foreach (Binoculars b in binos) {
            if (b.Equal(area, bino.SourceId)) {
                matchFound = true;
                break;
            }
        }
        if (!matchFound) {
            binos.Add(new Binoculars(area, bino.SourceId));
        }

        orig(bino, player);
    }

    private static bool CountPlant(On.Celeste.PlayerCollider.orig_Check orig, PlayerCollider collider, Player player) {
        bool result = orig(collider, player);

        if (result && collider.Entity?.Collider == null && collider?.Entity?.GetType().ToString() == "Celeste.Mod.JungleHelper.Entities.PredatorPlant") {
            ITJBingoModule.SaveData.PlantsHit++;

            List<Plants> plants = ITJBingoModule.SaveData.PlantsList;
            AreaKey area = player.SceneAs<Level>().Session.Area;

            bool matchFound = false;
            foreach (Plants b in plants) {
                if (b.Equal(area, collider.Entity.SourceId)) {
                    matchFound = true;
                    break;
                }
            }
            if (!matchFound) {
                plants.Add(new Plants(area, collider.Entity.SourceId));
            }
        }

        return result;
    }

    private static bool CountPotH(On.Celeste.Actor.orig_MoveH orig, Actor pot, float dist, Collision onCollide, Solid pusher) {
        bool canBreak = pot.GetType().ToString() == "Celeste.Mod.JungleHelper.Entities.BreakablePot" && !DynamicData.For(pot).Get<bool>("broken");

        bool result = orig(pot, dist, onCollide, pusher);

        if (canBreak && DynamicData.For(pot).Get<bool>("broken")) {
            ITJBingoModule.SaveData.PotsSmashed++;
        }

        return result;
    }

    private static bool CountPotV(On.Celeste.Actor.orig_MoveV orig, Actor pot, float dist, Collision onCollide, Solid pusher) {
        bool canBreak = pot.GetType().ToString() == "Celeste.Mod.JungleHelper.Entities.BreakablePot" && !DynamicData.For(pot).Get<bool>("broken");

        bool result = orig(pot, dist, onCollide, pusher);

        if (canBreak && DynamicData.For(pot).Get<bool>("broken")) {
            ITJBingoModule.SaveData.PotsSmashed++;
        }

        return result;
    }

    private static void CountComf(On.Monocle.Entity.orig_Update orig, Entity trigger) {
        orig(trigger);

        if (trigger is MiniTextboxTrigger
            && trigger.CollideFirst<Player>() is Player player
            && !player.CanUnDuck
            && player.OnGround(3)) {

            List<Comfs> comfs = ITJBingoModule.SaveData.ComfsList;
            AreaKey area = player.SceneAs<Level>().Session.Area;

            bool matchFound = false;
            foreach (Comfs b in comfs) {
                if (b.Equal(area, trigger.SourceId)) {
                    matchFound = true;
                    break;
                }
            }
            if (!matchFound) {
                comfs.Add(new Comfs(area, trigger.SourceId));
            }
        }
    }

    private static void CountStrawberry(On.Celeste.Strawberry.orig_OnCollect orig, Strawberry berry) {
        if (!berry.collected && !SaveData.Instance.CheckStrawberry(berry.SourceId)) {
            if (berry.SourceData.Bool("winged") || berry.SourceData.Name == "JungleHelper/TreeDepthController") {
                ITJBingoModule.SaveData.WingedBerries++;
            }
            if ((berry.SourceData.Nodes?.Length ?? 0) > 0) {
                ITJBingoModule.SaveData.SeededBerries++;
            }
        }

        orig(berry);
    }
}
