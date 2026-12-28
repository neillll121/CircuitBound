#if UNITY_EDITOR
using System;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

namespace CircuitBound.PCAssembly
{
    // Only for the Unity Editor. Puts a pretend card on a pretend table, so the AR lesson can be
    // checked without a phone. Press the left and right arrow keys to change the card.
    public class ARCardPreview : MonoBehaviour
    {
        private const string CardFolder = "Assets/_Project/Art/ARCards/";
        private const float CardWidth = 0.12f;

        private static readonly string[] Cards =
        {
            "Case", "Motherboard", "Cpu", "Cooler", "Ram", "Ssd", "Hdd", "PowerSupply",
            "GraphicsCard", "Cables", "Peripherals", ARCardScanner.BuildCard
        };

        private Action<string> cardScanned;
        private Action<Vector3, Quaternion, float> placeOnCard;
        private Material cardMaterial;
        private int index;
        private bool started;

        public void Open(Camera view, TMP_Text hint, Action<string> onScanned, Action<Vector3, Quaternion, float> onPlace)
        {
            cardScanned = onScanned;
            placeOnCard = onPlace;
            hint.text = "Editor preview: arrow keys change the card";

            TrackedPoseDriver driver = view.GetComponent<TrackedPoseDriver>();
            if (driver != null) driver.enabled = false;
            view.transform.SetPositionAndRotation(new Vector3(0f, 0.36f, -0.44f), Quaternion.Euler(48f, 0f, 0f));
            view.backgroundColor = new Color(0.45f, 0.42f, 0.38f);

            GameObject card = GameObject.CreatePrimitive(PrimitiveType.Quad);
            card.name = "Preview card";
            card.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            card.transform.localScale = Vector3.one * CardWidth;
            cardMaterial = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            card.GetComponent<Renderer>().sharedMaterial = cardMaterial;
        }

        private void Update()
        {
            // The first card waits until the lesson has built its parts.
            if (!started) Scan();
            started = true;

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.rightArrowKey.wasPressedThisFrame) Change(1);
            if (keyboard != null && keyboard.leftArrowKey.wasPressedThisFrame) Change(-1);
            placeOnCard(Vector3.zero, Quaternion.identity, CardWidth);
        }

        private void Change(int step)
        {
            index = (index + step + Cards.Length) % Cards.Length;
            Scan();
        }

        private void Scan()
        {
            cardMaterial.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(CardFolder + Cards[index] + ".png"));
            cardScanned(Cards[index]);
        }

        private void OnDestroy()
        {
            Destroy(cardMaterial);
        }
    }
}
#endif
