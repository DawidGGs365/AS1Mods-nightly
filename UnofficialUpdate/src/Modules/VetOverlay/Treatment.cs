using System;
using System.Collections.Generic;
using I2.Loc;

namespace UnofficialUpdate.Modules.VetOverlay
{
    /// <summary>
    /// The same data the medical chart shows: diagnosed diseases (Disease.IsDiagnosed), their current treatment step,
    /// and each active, unfinished medication of that step with its applied / required doses and the
    /// time until the next dose (MedicationGuidelines.NeedsMedicine = give it now).
    /// </summary>
    internal static class Treatment
    {
        internal readonly struct Line
        {
            public readonly MedicineType Medicine;
            public readonly int Applied, Required;
            public readonly bool Due;
            public readonly TimeSpan Remaining;

            public Line(MedicationGuidelines g)
            {
                Medicine = g.RequiredMedicineType;
                Applied = g.AppliedAmount;
                Required = g.RequiredAmount;
                Due = g.NeedsMedicine;
                Remaining = g.TimeToNextDosage;
            }
        }

        private static IEnumerable<MedicationGuidelines> Active(AnimalInfo animal)
        {
            var ctrl = animal.DiseasesController;
            if (ctrl == null || !ctrl.IsSick) yield break;
            foreach (var d in ctrl.AnimalDiseases)
            {
                if (d == null || !d.IsDiagnosed) continue;
                var step = d.CurrentTreatmentStep;
                if (step?.MedicationGuidelines == null) continue;
                foreach (var g in step.MedicationGuidelines)
                    if (g != null && g.IsActive && !g.IsCompleted) yield return g;
            }
        }

        public static bool HasAny(AnimalInfo animal)
        {
            foreach (var _ in Active(animal)) return true;
            return false;
        }

        public static void Collect(AnimalInfo animal, List<Line> into)
        {
            into.Clear();
            foreach (var g in Active(animal)) into.Add(new Line(g));
        }

        // TranslationKeys.GetMedicineTranslationKey: "MEDICINE/Medicine/" + type (the medical chart's names).
        private static readonly Dictionary<MedicineType, string> Names = new Dictionary<MedicineType, string>();
        private static string _language = "";

        public static string NameOf(MedicineType type)
        {
            if (_language != LocalizationManager.CurrentLanguage) { Names.Clear(); _language = LocalizationManager.CurrentLanguage; }
            if (!Names.TryGetValue(type, out var name))
            {
                name = LocalizationManager.GetTranslation("MEDICINE/Medicine/" + type);
                if (string.IsNullOrEmpty(name)) name = type.ToString();
                Names[type] = name;
            }
            return name;
        }
    }
}
