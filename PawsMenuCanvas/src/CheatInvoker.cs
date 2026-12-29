using System;
using System.Collections.Generic;
using System.Reflection;

internal class CheatInvoker
{
    private readonly Dictionary<string, MethodInfo> methods = new();
    private Func<Type, object> findObject;
    private object consoleCmd;

    public bool IsReady => consoleCmd != null;

    public CheatInvoker() { }

    public void TryHookConsole(Func<Type, object> findObject)
    {
        this.findObject = findObject;

        var type = Type.GetType("ConsoleCommands, Assembly-CSharp");
        if (type == null) return;

        consoleCmd = findObject(type);
        if (consoleCmd == null) return;

        foreach (var name in CheatData.Methods)
        {
            var mi = type.GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic);
            if (mi != null) methods[name] = mi;
        }
    }

    public void Invoke(string name)
    {
        if (!IsReady || !methods.TryGetValue(name, out var mi)) return;
        mi.Invoke(consoleCmd, null);

        if (name == "AllAnimalsHappy")
            FixHygiene();
    }

    private void FixHygiene()
    {
        var dbType = Type.GetType("MyAnimalsDataBase, Assembly-CSharp");
        if (dbType == null) return;

        var db = findObject(dbType);
        if (db == null) return;

        var animals = dbType.GetMethod("GetAnimals", BindingFlags.Instance | BindingFlags.Public)
                            ?.Invoke(db, null) as System.Collections.IList;
        if (animals == null) return;

        foreach (var adopted in animals)
        {
            var adoptedType = adopted.GetType();

            // AnimalInfo on AdoptedAnimalInfo may be a public field, not a property
            object animalInfo = adoptedType.GetProperty("AnimalInfo", BindingFlags.Instance | BindingFlags.Public)
                                           ?.GetValue(adopted)
                             ?? adoptedType.GetField("AnimalInfo", BindingFlags.Instance | BindingFlags.Public)
                                           ?.GetValue(adopted);
            if (animalInfo == null) continue;

            var hygieneCtrl = animalInfo.GetType()
                .GetProperty("HygieneController", BindingFlags.Instance | BindingFlags.Public)
                ?.GetValue(animalInfo);
            if (hygieneCtrl == null) continue;

            hygieneCtrl.GetType()
                .GetMethod("SetHygiene", BindingFlags.Instance | BindingFlags.Public)
                ?.Invoke(hygieneCtrl, new object[] { 100f });
        }
    }
}
