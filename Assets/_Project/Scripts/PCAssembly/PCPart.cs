using System.Collections.Generic;
using UnityEngine;

namespace CircuitBound.PCAssembly
{
    // One 3D part in the scene. It builds itself from the shapes in PCPartLibrary.
    public class PCPart : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private static readonly Color HighlightColor = new Color(1f, 0.75f, 0.2f);

        private readonly List<Renderer> renderers = new List<Renderer>();
        private readonly List<Collider> colliders = new List<Collider>();
        private readonly Dictionary<Color, Material> materials = new Dictionary<Color, Material>();

        // Keeps these types in the Android build. CreatePrimitive needs them.
#pragma warning disable 0169
        private BoxCollider boxCollider;
        private CapsuleCollider capsuleCollider;
        private MeshFilter meshFilter;
        private MeshRenderer meshRenderer;
#pragma warning restore 0169

        public PartInfo Info { get; private set; }

        public void Build(PartInfo info, Material baseMaterial)
        {
            Info = info;
            name = info.Name;

            foreach (Shape shape in info.Shapes)
            {
                GameObject piece = GameObject.CreatePrimitive(shape.Type);
                piece.transform.SetParent(transform, false);

                if (shape.IsCable)
                {
                    Vector3 direction = shape.End - shape.Position;
                    piece.transform.localPosition = (shape.Position + shape.End) / 2f;
                    piece.transform.localRotation = Quaternion.LookRotation(direction);
                    piece.transform.localScale = new Vector3(shape.Size.x, shape.Size.y, direction.magnitude + shape.Size.x);
                }
                else
                {
                    piece.transform.localPosition = shape.Position;
                    piece.transform.localRotation = Quaternion.Euler(shape.Rotation);
                    piece.transform.localScale = shape.Size;
                }

                Renderer pieceRenderer = piece.GetComponent<Renderer>();
                pieceRenderer.sharedMaterial = GetMaterial(shape.Color, baseMaterial);
                renderers.Add(pieceRenderer);
                colliders.Add(piece.GetComponent<Collider>());
            }
        }

        // Hides only this part. Parts attached to it, like the CPU on the motherboard, are not affected.
        public void SetVisible(bool visible)
        {
            foreach (Renderer item in renderers) item.enabled = visible;
            foreach (Collider item in colliders) item.enabled = visible;
        }

        // 0 is the normal color, 1 is the full highlight.
        public void SetHighlight(float amount)
        {
            foreach (KeyValuePair<Color, Material> item in materials)
            {
                item.Value.SetColor(BaseColor, Color.Lerp(item.Key, HighlightColor, amount));
            }
        }

        // The box around this part in the scene. The File Sharing and Network modules use this one.
        public Bounds GetBounds()
        {
            Bounds bounds = renderers[0].bounds;
            foreach (Renderer item in renderers) bounds.Encapsulate(item.bounds);
            return bounds;
        }

        // The box around this part, measured inside the given object. It stays correct when that
        // object is moved, turned or resized, which happens in AR.
        public Bounds GetBounds(Transform space)
        {
            Bounds bounds = new Bounds();
            bool started = false;
            foreach (Renderer item in renderers)
            {
                Matrix4x4 toSpace = space.worldToLocalMatrix * item.transform.localToWorldMatrix;
                Bounds piece = item.localBounds;
                for (int corner = 0; corner < 8; corner++)
                {
                    Vector3 side = new Vector3((corner & 1) * 2 - 1, (corner & 2) - 1, (corner & 4) / 2 - 1);
                    Vector3 point = toSpace.MultiplyPoint3x4(piece.center + Vector3.Scale(piece.extents, side));
                    if (started) bounds.Encapsulate(point);
                    else bounds = new Bounds(point, Vector3.zero);
                    started = true;
                }
            }
            return bounds;
        }

        private Material GetMaterial(Color color, Material baseMaterial)
        {
            if (!materials.TryGetValue(color, out Material material))
            {
                material = new Material(baseMaterial);
                material.SetColor(BaseColor, color);
                materials.Add(color, material);
            }
            return material;
        }

        private void OnDestroy()
        {
            foreach (Material material in materials.Values) Destroy(material);
        }
    }
}
