using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UnofficialUpdate.Modules.Clothing;

/// <summary>Costume pieces a pet wears outside the photo table. Lives on the pet's AnimalBehaviourController object.</summary>
public class WornOutfit : MonoBehaviour
{
    private class Piece
    {
        public DecorationType Type;
        public string Prefab = "";
        public readonly List<GameObject> Objects = new();
    }

    private readonly List<Piece> _pieces = new();

    public static WornOutfit? Get(AnimalInfo animal) =>
        animal != null && animal.AnimalBehaviourController != null
            ? animal.AnimalBehaviourController.GetComponent<WornOutfit>()
            : null;

    public static WornOutfit GetOrAdd(AnimalInfo animal)
    {
        var go = animal.AnimalBehaviourController.gameObject;
        return go.GetComponent<WornOutfit>() ?? go.AddComponent<WornOutfit>();
    }

    public IEnumerable<KeyValuePair<DecorationType, string>> Items =>
        _pieces.Select(p => new KeyValuePair<DecorationType, string>(p.Type, p.Prefab));

    public bool IsEmpty => _pieces.Count == 0;

    /// <summary>Takes an already spawned costume object (vanilla photo-table copy) and binds it to the pet.</summary>
    public void Adopt(AnimalInfo animal, DecorationType type, string prefab, GameObject decoration)
    {
        Remove(type);
        var piece = new Piece { Type = type, Prefab = prefab };
        piece.Objects.Add(decoration);
        Bind(animal, decoration, piece.Objects);
        _pieces.Add(piece);
    }

    /// <summary>Spawns a costume prefab on the pet the same way AnimalDecoration.SpawnDecoration does, then binds it.</summary>
    public void Spawn(AnimalInfo animal, DecorationType type, GameObject prefab)
    {
        var parent = animal.AnimalBehaviourController.transform;
        var go = Instantiate(prefab, parent.position, parent.rotation);
        go.transform.SetParent(parent);
        foreach (var smr in go.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            if (smr.sharedMesh == null || smr.sharedMesh.blendShapeCount == 0) continue;
            string n = parent.gameObject.name; // vanilla AnimalDecoration.SetCorrectBlendShapes
            smr.SetBlendShapeWeight(0, n.Contains("Shepard Variant 3") || n.Contains("Terrier") ? 100f : 0f);
        }
        Adopt(animal, type, prefab.name, go);
    }

    public void Remove(DecorationType type)
    {
        for (int i = _pieces.Count - 1; i >= 0; i--)
        {
            if (_pieces[i].Type != type) continue;
            foreach (var o in _pieces[i].Objects) if (o != null) Destroy(o);
            _pieces.RemoveAt(i);
        }
    }

    public void Clear()
    {
        foreach (var p in _pieces) foreach (var o in p.Objects) if (o != null) Destroy(o);
        _pieces.Clear();
    }

    private void OnDestroy() => Clear();

    /// <summary>
    /// The costume's own Animator only gets synced once by vanilla, so off the table it would drift. Instead every
    /// SkinnedMeshRenderer is pointed at the pet's bones (same rig, matched by name) and rigid renderers are parented to
    /// the matching pet bone; the costume Animator is then switched off.
    /// </summary>
    private void Bind(AnimalInfo animal, GameObject decoration, List<GameObject> owned)
    {
        var bones = BoneMap(animal, decoration);

        foreach (var anim in decoration.GetComponentsInChildren<Animator>(true)) anim.enabled = false;

        foreach (var smr in decoration.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            var src = smr.bones;
            var dst = new Transform[src.Length];
            bool ok = true;
            for (int i = 0; i < src.Length; i++)
            {
                if (src[i] == null) continue;
                if (!bones.TryGetValue(src[i].name, out dst[i])) { ok = false; break; }
            }
            if (!ok) { Plugin.Log.LogDebug($"{decoration.name}/{smr.name}: bones don't match the pet rig, left as is"); continue; }
            smr.bones = dst;
            if (smr.rootBone != null && bones.TryGetValue(smr.rootBone.name, out var root)) smr.rootBone = root;
        }

        foreach (var r in decoration.GetComponentsInChildren<Renderer>(true))
        {
            if (r is SkinnedMeshRenderer) continue;
            var t = r.transform;
            for (var anc = t.parent; anc != null && anc != decoration.transform.parent; anc = anc.parent)
            {
                if (!bones.TryGetValue(anc.name, out var bone)) continue;
                var pos = anc.InverseTransformPoint(t.position);
                var rot = Quaternion.Inverse(anc.rotation) * t.rotation;
                t.SetParent(bone, false);
                t.localPosition = pos;
                t.localRotation = rot;
                owned.Add(t.gameObject);
                break;
            }
        }
    }

    /// <summary>Name -> transform of the pet's own hierarchy (breadth first, costume objects excluded).</summary>
    private Dictionary<string, Transform> BoneMap(AnimalInfo animal, GameObject binding)
    {
        var skip = new HashSet<Transform> { binding.transform };
        foreach (var p in _pieces) foreach (var o in p.Objects) if (o != null) skip.Add(o.transform);
        foreach (var o in ExtraExclude) if (o != null) skip.Add(o.transform);

        var map = new Dictionary<string, Transform>();
        var queue = new Queue<Transform>();
        queue.Enqueue(animal.transform);
        while (queue.Count > 0)
        {
            var t = queue.Dequeue();
            if (!map.ContainsKey(t.name)) map[t.name] = t;
            foreach (Transform c in t) if (!skip.Contains(c)) queue.Enqueue(c);
        }
        return map;
    }

    /// <summary>Other costume objects still under the pet while a batch is being adopted (vanilla photo-table copies).</summary>
    public static List<GameObject> ExtraExclude = new();
}
