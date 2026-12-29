#nullable disable
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace UnofficialUpdate.Modules.PlayerTweaks
{
    /// Jump (Space) and walking speed.
    [HarmonyPatch]
    internal static class JumpPatch
    {
        private static MethodBase TargetMethod() => AccessTools.Method("PlayerMovement:MovePlayer");

        private static void Postfix(object __instance)
        {
            if (!Cfg.JumpEnabled.Value || !Input.GetKeyDown(KeyCode.Space)) return;
            var rig = Traverse.Create(__instance).Field("_rig").GetValue<Rigidbody>();
            if (rig != null) rig.AddForce(Vector3.up * Cfg.JumpForce.Value, ForceMode.VelocityChange);
        }
    }

    [HarmonyPatch(typeof(PlayerMovement), "SetSpeed")]
    internal static class SpeedPatch
    {
        // PlayerMovement.Speed is a plain public field (vanilla 33), so remember it: the multiplier is applied to it, and it is put back when the switch is off.
        private static float? _vanilla;

        private static void Prefix(PlayerMovement __instance)
        {
            if (Cfg.SpeedEnabled.Value)
            {
                if (_vanilla == null) _vanilla = __instance.Speed;
                __instance.Speed = _vanilla.Value * Cfg.SpeedMultiplier.Value;
            }
            else if (_vanilla != null)
            {
                __instance.Speed = _vanilla.Value;
            }
        }
    }
}
