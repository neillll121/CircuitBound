#if UNITY_EDITOR
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace CircuitBound.PCAssembly
{
    // Only for the Unity Editor. Puts a pretend card on a pretend table, so the AR lesson can be
    // checked without a phone. Press the left and right arrow keys to change the card.
    public class ARCardPreview : MonoBehaviour
    {
        private const float CardWidth = 0.12f;

        private CardLesson lesson;
        private ARStageView stage;
        private string[] cards;
        private string cardFolder;
        private Material cardMaterial;
        private int index;
        private bool started;

        public void Open(Camera view, TMP_Text hint, CardLesson newLesson, ARTrackedImageManager images, ARStageView newStage)
        {
            lesson = newLesson;
            stage = newStage;
            cards = lesson.Cards;
            // The card pictures are in the same folder as the module's card library.
            cardFolder = Path.GetDirectoryName(AssetDatabase.GetAssetPath((XRReferenceImageLibrary)images.referenceLibrary)).Replace('\\', '/');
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
            stage.PlaceOnCard(Vector3.zero, Quaternion.identity, CardWidth);
        }

        private void Change(int step)
        {
            index = (index + step + cards.Length) % cards.Length;
            Scan();
        }

        private void Scan()
        {
            cardMaterial.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(cardFolder + "/" + cards[index] + ".png"));
            if (lesson.ActivityCard == "") lesson.OpenCard(cards[index]);
        }

        private void OnDestroy()
        {
            Destroy(cardMaterial);
        }
    }
}
#endif
