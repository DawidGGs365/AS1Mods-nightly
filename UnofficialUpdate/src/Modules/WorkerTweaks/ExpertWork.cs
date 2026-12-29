using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace UnofficialUpdate.Modules.WorkerTweaks
{
    /// <summary>
    /// Runs expert helpers. Vanilla HelpersManager gives each helper one job with a 3-5 min timer and calls
    /// CleanerAssigment / CaretakerAssigment when it runs out. Experts get one such timer per job that's switched on
    /// (same intervals, same vanilla task methods), plus a medicine round.
    /// </summary>
    internal sealed class ExpertWork : MonoBehaviour
    {
        public HelpersManager Manager = null!;

        private static readonly Action<HelpersManager, HelperInfo> Cleaner =
            AccessTools.MethodDelegate<Action<HelpersManager, HelperInfo>>(AccessTools.Method(typeof(HelpersManager), "CleanerAssigment"));
        private static readonly Action<HelpersManager, HelperInfo> Caretaker =
            AccessTools.MethodDelegate<Action<HelpersManager, HelperInfo>>(AccessTools.Method(typeof(HelpersManager), "CaretakerAssigment"));
        private static readonly AccessTools.FieldRef<HelpersManager, float> MinInterval = AccessTools.FieldRefAccess<HelpersManager, float>("_minAssignmentInterval");
        private static readonly AccessTools.FieldRef<HelpersManager, float> MaxInterval = AccessTools.FieldRefAccess<HelpersManager, float>("_maxAssignmentInterval");
        private static readonly AccessTools.FieldRef<HelpersManager, SignalBus> BusRef = AccessTools.FieldRefAccess<HelpersManager, SignalBus>("_signalBus");
        private static readonly AccessTools.FieldRef<HelpersManager, FundsManager> FundsRef = AccessTools.FieldRefAccess<HelpersManager, FundsManager>("_fundsManager");
        private static readonly AccessTools.FieldRef<HelpersManager, PlayerInfo> PlayerRef = AccessTools.FieldRefAccess<HelpersManager, PlayerInfo>("_playerInfo");

        // Medicine rounds are more frequent than chores: doses have their own timers and late doses hurt.
        private const float MinMedicineInterval = 60f, MaxMedicineInterval = 120f;

        private sealed class Timers
        {
            public float Cleaner = -1, Caretaker = -1, Medicine = -1;
        }

        private readonly Dictionary<HelperInfo, Timers> _timers = new Dictionary<HelperInfo, Timers>();
        private float _pruneIn;

        private float ChoreInterval() => Random.Range(MinInterval(Manager), MaxInterval(Manager));
        private static float MedicineInterval() => Random.Range(MinMedicineInterval, MaxMedicineInterval);

        // Timers run in minutes, so 4 checks a second are plenty (vanilla's own helper loop runs every frame).
        private const float TickInterval = 0.25f;
        private float _pending;

        private void Update()
        {
            if (Manager == null || !Cfg.SkilledWorkers.Value) return;
            _pending += Time.deltaTime;
            if (_pending < TickInterval) return;
            float dt = _pending;
            _pending = 0f;
            Tick(Manager.HiredHelpersDogsCats, ShelterName.Main, dt);
            Tick(Manager.HiredHelpersHorses, ShelterName.Horses, dt);

            if ((_pruneIn -= dt) <= 0f)
            {
                _pruneIn = 10f;
                foreach (var h in _timers.Keys.ToList())
                    if (!Manager.HiredHelpersDogsCats.Contains(h) && !Manager.HiredHelpersHorses.Contains(h)) _timers.Remove(h);
            }
        }

        private void Tick(List<HelperInfo> hired, ShelterName shelter, float dt)
        {
            for (int i = 0; i < hired.Count; i++)
            {
                var h = hired[i];
                if (!Tiers.IsExpert(h)) continue;
                if (!_timers.TryGetValue(h, out var t)) _timers[h] = t = new Timers();

                if (!Tiers.Has(h, HelperAssignmentType.Cleaner)) t.Cleaner = -1;
                else if (Due(ref t.Cleaner, dt, true)) Safe(() => Cleaner(Manager, h));
                if (!Tiers.Has(h, HelperAssignmentType.Caretaker)) t.Caretaker = -1;
                else if (Due(ref t.Caretaker, dt, true)) Safe(() => Caretaker(Manager, h));
                if (Cfg.ExpertMedicine.Value == MedicineMode.Off) t.Medicine = -1;
                else if (Due(ref t.Medicine, dt, false)) Safe(() => Medicine.TryGive(this, h, shelter));
            }
        }

        /// <summary>-1 = job just switched on: start a fresh interval, like vanilla does when a job is assigned.</summary>
        private bool Due(ref float timer, float dt, bool chore)
        {
            if (timer < 0f) { timer = chore ? ChoreInterval() : MedicineInterval(); return false; }
            timer -= dt;
            if (timer > 0f) return false;
            timer = chore ? ChoreInterval() : MedicineInterval();
            return true;
        }

        private static void Safe(Action work)
        {
            try { work(); }
            catch (Exception ex) { Plugin.Log.LogError($"Expert helper task failed: {ex}"); }
        }

        internal SignalBus Bus => BusRef(Manager);
        internal FundsManager Funds => FundsRef(Manager);
        internal PlayerInfo Player => PlayerRef(Manager);

        private DiContainer? _container;

        internal T? Resolve<T>() where T : class
        {
            if (_container == null) _container = Object.FindObjectOfType<SceneContext>()?.Container ?? ProjectContext.Instance?.Container;
            return _container?.TryResolve<T>();
        }
    }
}
