using HarmonyLib;
using UnityEngine;

namespace UnofficialUpdate.Modules.PetAnimFix;

/// <summary>
/// AnimalCustomRigController = procedural head look (at the camera or an action target), applied in
/// LateUpdate on top of the animation. Vanilla problems:
///  1. No angle limit: anything in the front half-space (up to ~90 deg sideways, any height) gets a
///     full-weight look, so the neck cranes into unnatural poses.
///  2. Weight easing is SmoothStep(f, v, dt * speed) per frame: frame-rate dependent. At 30 FPS it
///     moves ~18% per frame vs ~5% at 60 FPS, so heads snap around ~3x harder at low FPS.
/// We keep the vanilla logic (random/always/off, targets) but use a 60 FPS-equivalent exponential
/// ease and clamp the look direction to a natural cone in the animal's local space.
/// </summary>
[HarmonyPatch(typeof(AnimalCustomRigController))]
internal static class HeadLookPatch
{
    private const float MaxYaw = 70f;       // sideways
    private const float MaxPitchUp = 40f;
    private const float MaxPitchDown = 30f;
    private const float ViewCone = 100f;    // beyond this yaw the animal stops looking (vanilla ~90 hemisphere)

    private static readonly AccessTools.FieldRef<AnimalCustomRigController, Transform> PlayerCam = F<Transform>("_playerCam");
    private static readonly AccessTools.FieldRef<AnimalCustomRigController, Transform> AimPoint = F<Transform>("_headAimTargetPoint");
    private static readonly AccessTools.FieldRef<AnimalCustomRigController, Transform> HeadBone = F<Transform>("_headBone");
    private static readonly AccessTools.FieldRef<AnimalCustomRigController, Transform> ToRotate = F<Transform>("_toRotate");
    private static readonly AccessTools.FieldRef<AnimalCustomRigController, Transform> ToRotateForBone = F<Transform>("_toRotateForBone");
    private static readonly AccessTools.FieldRef<AnimalCustomRigController, Transform> AimTarget = F<Transform>("_headAimTarget");
    private static readonly AccessTools.FieldRef<AnimalCustomRigController, float> Speed = F<float>("_speed");
    private static readonly AccessTools.FieldRef<AnimalCustomRigController, float> Force = F<float>("_force");
    private static readonly AccessTools.FieldRef<AnimalCustomRigController, float> AimValue = F<float>("_headAimValue");
    private static readonly AccessTools.FieldRef<AnimalCustomRigController, float> SadTemp = F<float>("_sadTempValue");

    private static AccessTools.FieldRef<AnimalCustomRigController, T> F<T>(string name) =>
        AccessTools.FieldRefAccess<AnimalCustomRigController, T>(name);

    /// <summary>Vanilla SmoothStep easing as it behaves at 60 FPS, applied for any dt.</summary>
    private static float Ease(float from, float to, float speed, float dt)
    {
        float x = Mathf.Clamp01(speed / 60f);
        float k60 = x * x * (3f - 2f * x);
        float k = 1f - Mathf.Pow(1f - k60, dt * 60f);
        return Mathf.Lerp(from, to, k);
    }

    /// <summary>Direction from head to target in the animal's local space: yaw (deg, +right), pitch (deg, +up).</summary>
    private static void Angles(Transform body, Vector3 worldDir, out float yaw, out float pitch)
    {
        Vector3 l = body.InverseTransformDirection(worldDir);
        yaw = Mathf.Atan2(l.x, l.z) * Mathf.Rad2Deg;
        pitch = Mathf.Atan2(l.y, new Vector2(l.x, l.z).magnitude) * Mathf.Rad2Deg;
    }

    [HarmonyPrefix]
    [HarmonyPatch("HeadAimProcess")]
    private static bool HeadAimProcess(AnimalCustomRigController __instance)
    {
        Transform aimPoint = AimPoint(__instance);
        Transform head = HeadBone(__instance);
        if (aimPoint == null || head == null) return true;

        Transform target = AimTarget(__instance);
        Transform cam = PlayerCam(__instance);
        Vector3 targetPos = target != null ? target.position : cam != null ? cam.position : aimPoint.position;

        ref float force = ref Force(__instance);
        ref float aimValue = ref AimValue(__instance);
        float speed = Speed(__instance);
        float dt = Time.deltaTime;

        Angles(__instance.transform, targetPos - head.position, out float yaw, out _);
        if (Mathf.Abs(yaw) > ViewCone)
        {
            force = Ease(force, 0f, speed, dt);
            aimValue = 0f;
        }
        else
        {
            force = Ease(force, aimValue, speed, dt);
        }
        aimPoint.position = targetPos;

        // vanilla mode handling
        switch (__instance.HeadAiming)
        {
            case LookingAtTarget.Off:
                if (__instance.IsInvoking("ChangeHeadAimWeight")) __instance.CancelInvoke("ChangeHeadAimWeight");
                aimValue = 0f;
                break;
            case LookingAtTarget.Always:
                if (__instance.IsInvoking("ChangeHeadAimWeight")) __instance.CancelInvoke("ChangeHeadAimWeight");
                aimValue = 1f;
                break;
            case LookingAtTarget.Randomly:
                if (!__instance.IsInvoking("ChangeHeadAimWeight"))
                    __instance.Invoke("ChangeHeadAimWeight", Random.Range(4, 8));
                break;
        }
        return false;
    }

    [HarmonyPrefix]
    [HarmonyPatch("LookAtTarget")]
    private static bool LookAtTarget(AnimalCustomRigController __instance)
    {
        if (SadTemp(__instance) > 0f) return true; // unused "sad" pose path: leave vanilla

        Transform toRotate = ToRotate(__instance);
        Transform forBone = ToRotateForBone(__instance);
        Transform head = HeadBone(__instance);
        Transform aimPoint = AimPoint(__instance);
        if (toRotate == null || forBone == null || head == null || aimPoint == null) return true;

        float force = Force(__instance);
        // aim point is a child of toRotate: read it before moving toRotate
        Vector3 targetPos = aimPoint.position;
        Vector3 headPos = head.position;
        toRotate.position = headPos;
        if (force <= 0.0001f) return false; // no visible effect, skip the math

        Transform body = __instance.transform;
        Vector3 dir = targetPos - headPos;
        if (dir.sqrMagnitude < 1e-6f) return false;

        Angles(body, dir, out float yaw, out float pitch);
        yaw = Mathf.Clamp(yaw, -MaxYaw, MaxYaw);
        pitch = Mathf.Clamp(pitch, -MaxPitchDown, MaxPitchUp);
        Vector3 local = Quaternion.Euler(-pitch, yaw, 0f) * Vector3.forward;
        Vector3 worldDir = body.TransformDirection(local);

        toRotate.rotation = Quaternion.LookRotation(worldDir, Vector3.up); // same up as vanilla LookAt
        head.rotation = Quaternion.Slerp(head.rotation, forBone.rotation, force);
        return false;
    }
}
