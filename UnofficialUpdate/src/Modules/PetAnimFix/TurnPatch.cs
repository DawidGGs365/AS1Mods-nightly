using HarmonyLib;
using UnityEngine;

namespace UnofficialUpdate.Modules.PetAnimFix;

/// <summary>
/// Replaces AnimalAnimationController.HandleSmoothRotation, which drives the animator "Turning"
/// blend (dog/cat trees expect -1..1, some -0.5..0.5).
///
/// Vanilla bugs:
///  1. Quaternion.ToAngleAxis returns 0..360 deg. When the per-frame delta quaternion has w &lt; 0
///     (happens whenever the two rotations sit in opposite hemispheres, e.g. heading crossing 180),
///     a 1 deg left turn is read as a 359 deg right turn -> target ~120 instead of ~1, the smoothed
///     value saturates and the animal walks with its neck twisted for 1-2 seconds.
///  2. Turn rate is measured per frame, so the blend depends on FPS. Agents turn at 200 deg/s, which
///     at 60 FPS gives 200/60/3 = 1.1 = exactly the blend-tree end (horse: 90 deg/s -> 0.5 = its end),
///     so the original tuning was 60 FPS. We use deg/s / 180 = the same value at any frame rate.
/// The value is also clamped to the blend range so overshoot doesn't keep the twist on longer.
/// </summary>
[HarmonyPatch(typeof(AnimalAnimationController), "HandleSmoothRotation")]
internal static class TurnPatch
{
    // 60 FPS reference * vanilla divisor of 3
    private const float DegPerSecToBlend = 1f / 180f;

    private static readonly AccessTools.FieldRef<AnimalAnimationController, Quaternion> PreviousRotation =
        AccessTools.FieldRefAccess<AnimalAnimationController, Quaternion>("_previousRotation");
    private static readonly AccessTools.FieldRef<AnimalAnimationController, Vector3> AngularVelocity =
        AccessTools.FieldRefAccess<AnimalAnimationController, Vector3>("_angularVelocity");
    private static readonly AccessTools.FieldRef<AnimalAnimationController, float> RotationSmoothness =
        AccessTools.FieldRefAccess<AnimalAnimationController, float>("_rotationSmoothness");
    private static readonly AccessTools.FieldRef<AnimalAnimationController, float> TurnForceSmoothed =
        AccessTools.FieldRefAccess<AnimalAnimationController, float>("<TurnForceSmoothed>k__BackingField");

    private static bool Prefix(AnimalAnimationController __instance)
    {
        ref float turn = ref TurnForceSmoothed(__instance);
        float dt = Time.deltaTime;
        if (dt == 0f)
        {
            turn = 0f;
            return false;
        }

        ref Quaternion prev = ref PreviousRotation(__instance);
        Quaternion last = prev;
        Quaternion rot = __instance.transform.rotation;
        prev = rot;

        // first frame: _previousRotation is still default(0,0,0,0)
        if (last.x == 0f && last.y == 0f && last.z == 0f && last.w == 0f)
            return false;

        Quaternion delta = rot * Quaternion.Inverse(last);
        if (delta.w < 0f) // take the short way round (fix #1)
            delta = new Quaternion(-delta.x, -delta.y, -delta.z, -delta.w);

        delta.ToAngleAxis(out float angle, out Vector3 axis);
        Vector3 perFrame = angle * axis;
        AngularVelocity(__instance) = perFrame;

        float target = Mathf.Clamp(perFrame.y / dt * DegPerSecToBlend, -1f, 1f); // fix #2
        if (float.IsNaN(target)) target = 0f;
        if (float.IsNaN(turn)) turn = 0f;

        turn = Mathf.Lerp(turn, target, Time.smoothDeltaTime * RotationSmoothness(__instance));
        return false;
    }
}
