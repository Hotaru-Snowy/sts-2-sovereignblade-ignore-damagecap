using System;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using Godot.Bridge;

namespace Hotaru.STS2.Mod.SovereignBladeIgnoreDamageCap {
    [ModInitializer("Init")]
    public class Main {
        public static void Init() {
            try {
                var harmony = new Harmony("hotaru.sts2.mod.sovereignbladeignoredamagecap");
                harmony.PatchAll();
                ScriptManagerBridge.LookupScriptsInAssembly(typeof(Main).Assembly);
                Log.Info("[SovereignBladeIgnoreDamageCap] Mod initialized.");
            } catch (Exception e) {
                Log.Error($"[SovereignBladeIgnoreDamageCap] Initialization error: {e}");
            }
        }

        public static bool IsIgnoringCard(CardModel card) {
            return card is SovereignBlade; 
        }
    }

    public static class CommonPatchLogic {
        public static bool PrefixDamageCap(ref decimal __result, CardModel cardSource) {
            if (Main.IsIgnoringCard(cardSource)) {
                __result = decimal.MaxValue;
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(SlipperyPower), nameof(SlipperyPower.ModifyDamageCap))]
    public class SlipperyPatch {
        static bool Prefix(ref decimal __result, CardModel cardSource) => CommonPatchLogic.PrefixDamageCap(ref __result, cardSource);
    }

    [HarmonyPatch(typeof(HardToKillPower), nameof(HardToKillPower.ModifyDamageCap))]
    public class HardToKillPatch {
        static bool Prefix(ref decimal __result, CardModel cardSource) => CommonPatchLogic.PrefixDamageCap(ref __result, cardSource);
    }

    [HarmonyPatch(typeof(HardenedShellPower))]
    public class HardenedShellPatch {
        [HarmonyPatch(nameof(HardenedShellPower.ModifyDamageCap))]
        [HarmonyPrefix]
        static bool PrefixCap(ref decimal __result, CardModel cardSource) => CommonPatchLogic.PrefixDamageCap(ref __result, cardSource);

        [HarmonyPatch(nameof(HardenedShellPower.ModifyHpLostBeforeOstyLate))]
        [HarmonyPrefix]
        static bool PrefixModifyHp(ref decimal __result, decimal amount, CardModel cardSource) {
            if (Main.IsIgnoringCard(cardSource)) {
                __result = amount;
                return false;
            }
            return true;
        }

        [HarmonyPatch(nameof(HardenedShellPower.AfterDamageReceived))]
        [HarmonyPrefix]
        static bool PrefixAfterDamage(ref Task __result, CardModel cardSource) {
            if (Main.IsIgnoringCard(cardSource)) {
                __result = Task.CompletedTask;
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(IntangiblePower))]
    public class IntangiblePatch {
        [HarmonyPatch(nameof(IntangiblePower.ModifyHpLostAfterOsty))]
        [HarmonyPrefix]
        static bool PrefixModifyHp(ref decimal __result, decimal amount, CardModel cardSource) {
            if (Main.IsIgnoringCard(cardSource)) {
                __result = amount;
                return false;
            }
            return true;
        }

        [HarmonyPatch(nameof(IntangiblePower.ModifyDamageCap))]
        [HarmonyPrefix]
        static bool PrefixCap(ref decimal __result, CardModel cardSource) => CommonPatchLogic.PrefixDamageCap(ref __result, cardSource);
    }
}