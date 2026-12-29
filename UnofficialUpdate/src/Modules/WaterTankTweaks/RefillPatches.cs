#nullable disable
using HarmonyLib;
using UnityEngine;
using Zenject;

namespace UnofficialUpdate.Modules.WaterTankTweaks;
[HarmonyPatch(typeof(WaterBottle))]
public static class RefillPatches
{
    // True while our own tooltip / cursor is on screen (so we can clear it again)
    private static bool _wasCustomTooltipShown;

    // Worked out only when the focus changes: the look check runs every frame, and reading .name allocates.
    private static Interactable _lastInteractable;
    private static GameObject _lastObject;
    private static Transform _target;   // the focused water source, or null
    private static string _itemKey;     // I2 term of its name, or null

    private static bool LookingAtWater(PlayerHandle player)
    {
        Interactable interactable = player.FocusedInteractable();
        GameObject focused = player.FocusedObject();
        if (ReferenceEquals(interactable, _lastInteractable) && ReferenceEquals(focused, _lastObject))
            return _target != null;

        _lastInteractable = interactable;
        _lastObject = focused;
        _target = null;
        _itemKey = null;

        Furniture furniture = focused != null ? focused.GetComponentInParent<Furniture>() : null;
        if (!IsWaterSource(interactable) && !IsWaterSourceFurniture(furniture)) return false;

        _target = furniture != null ? furniture.transform : interactable.transform;
        if (furniture != null && furniture.Info != null) _itemKey = "Items Names/" + furniture.Info.ID;
        return true;
    }

    [HarmonyPatch("CheckIfLookingAtTarget")]
    [HarmonyPostfix]
    public static void Postfix_CheckIfLookingAtTarget(WaterBottle __instance, PlayerHandle ____player, SignalBus ____signalBus)
    {
        if (____player == null || ____signalBus == null)
        {
            return;
        }

        if (!Cfg.WaterRefill.Value)
        {
            // switched off while our tooltip was showing: take it down once
            if (_wasCustomTooltipShown)
            {
                ClearCustomTooltip(____signalBus);
                _wasCustomTooltipShown = false;
            }
            return;
        }

        if (LookingAtWater(____player))
        {
            ____signalBus.Fire(new ChangeCursorEvent { Cursor = CursorType.FillWater });
            ____signalBus.Fire(new SetTooltipEvent(TooltipType.Left, Loc.T("Refill Canister"), Color.white));
            ____signalBus.Fire(new SetTooltipEvent(TooltipType.Name, _itemKey ?? Loc.T("Water Source"), Color.white));
            ____signalBus.Fire(new PassTooltipTargetEvent { TargetByTransform = _target });
            _wasCustomTooltipShown = true;
        }
        else if (_wasCustomTooltipShown)
        {
            ClearCustomTooltip(____signalBus);
            _wasCustomTooltipShown = false;
        }
    }

    private static void ClearCustomTooltip(SignalBus signalBus)
    {
        signalBus.Fire(new ChangeCursorEvent { Cursor = CursorType.Normal });
        signalBus.Fire(new SetTooltipEvent(TooltipType.Left, string.Empty));
        signalBus.Fire(new SetTooltipEvent(TooltipType.Name, string.Empty));
        signalBus.Fire(new PassTooltipTargetEvent { TargetByTransform = null });
    }

    [HarmonyPatch("Use")]
    [HarmonyPrefix]
    public static bool Prefix_Use(WaterBottle __instance, PlayerHandle ____player, AudioClipDataBase ____audioClips)
    {
        if (!Cfg.WaterRefill.Value || ____player == null)
        {
            return true;
        }

        if (!LookingAtWater(____player)) return true;
        RefillCanister(__instance, ____audioClips);
        return false;
    }

    private static void RefillCanister(WaterBottle instance, AudioClipDataBase audioClips)
    {
        instance.FillWithWater(instance.MaxAmount);
        AudioSource component = instance.GetComponent<AudioSource>();
        
        if (component != null && audioClips != null)
        {
            component.PlayOneShot(audioClips.GetClip(SoundID.Bottle_filling));
        }
    }

    private static bool IsWaterSource(Interactable interactable)
    {
        if (interactable == null) return false;
        
        string name = interactable.name;
        return name.Contains("Fountain") || name.Contains("WateringTrough") || 
               name.Contains("RainwaterTank") || name.Contains("WaterBarrel") || 
               name.Contains("IBC");
    }

    private static bool IsWaterSourceFurniture(Furniture furniture)
    {
        if (furniture == null) return false;
        
        if (furniture.Info != null)
        {
            ItemID iD = furniture.Info.ID;
            if (iD == ItemID.Furniture_Outside_RainwaterTank || 
                iD == ItemID.Furniture_Outside_WaterBarrel || 
                iD == ItemID.Furniture_Outside_Fountain || 
                iD == ItemID.Furniture_WateringTrough)
            {
                return true;
            }
        }
        
        string name = furniture.name;
        return name.Contains("RainwaterTank") || name.Contains("WaterBarrel") || 
               name.Contains("IBC") || name.Contains("WaterCube");
    }
}