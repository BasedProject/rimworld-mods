using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace CustomOfTheSea {
    [StaticConstructorOnStartup]
    public static class CorpseMeatMod {
        static CorpseMeatMod() {
            new Harmony("local.customofthesea").PatchAll();
            Log.Message("Custom Of The Sea loaded.");
        }
    }

    [HarmonyPatch]
    public static class Patch_CorpseButcherProducts {
        /* NOTE:
         *  The normal amount is 140.
         */
        private const int MeatPerColonist = 1400;

        static System.Reflection.MethodBase TargetMethod() {
            return AccessTools.Method(
                typeof(Corpse),
                "ButcherProducts",
                new[] {
                    typeof(Pawn),
                    typeof(float)
                }
            );
        }

        public static void Postfix(Thing __instance, ref IEnumerable<Thing> __result) {
            Corpse corpse = __instance as Corpse;
            if (corpse == null) {
                return;
            }

            Pawn pawn = corpse.InnerPawn;
            if (pawn == null
            || !pawn.IsColonist
            || !pawn.RaceProps.Humanlike) {
                return;
            }

            List<Thing> extra = new List<Thing>();
            int remaining = MeatPerColonist;
            while (remaining > 0) {
                Thing meat = ThingMaker.MakeThing(ThingDefOf.Meat_Human);
                meat.stackCount = Math.Min(remaining, ThingDefOf.Meat_Human.stackLimit);
                remaining -= meat.stackCount;
                extra.Add(meat);
            }

            __result = (__result ?? Enumerable.Empty<Thing>()).Concat(extra);
        }
    }
}
