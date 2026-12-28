using System;
using TMPro;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace CircuitBound.PCAssembly
{
    // Starts the AR camera, looks for the printed cards, and tells the lesson which card was scanned.
    // Each card is named after its part, like Ram or Motherboard. The Build card opens the assembly steps.
    public class ARCardScanner : MonoBehaviour
    {
        public const string BuildCard = "Build";

        [Header("AR")]
        [SerializeField] private ARSession session;
        [SerializeField] private ARCameraManager cameraManager;
        [SerializeField] private ARTrackedImageManager imageManager;
        [SerializeField] private Camera arCamera;

        [Header("Lesson")]
        [SerializeField] private PCAssemblyManager lesson;
        [SerializeField] private ARStageView stage;

        [Header("Messages")]
        [SerializeField] private TMP_Text hintText;
        [SerializeField] private GameObject problemPanel;

        // The middle of the open area above the text panel.
        private static readonly Vector2 AimPoint = new Vector2(0.5f, 0.67f);
        private const float SwitchSeconds = 0.5f;

        private ARTrackedImage current;
        private ARTrackedImage candidate;
        private float candidateTime;

        private void OnEnable()
        {
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }

        private void OnDisable()
        {
            Screen.sleepTimeout = SleepTimeout.SystemSetting;
        }

        private void Start()
        {
            problemPanel.SetActive(false);
#if UNITY_EDITOR
            // The Unity Editor has no AR camera, so it shows the cards on a pretend table instead.
            if (session.subsystem == null)
            {
                gameObject.AddComponent<ARCardPreview>().Open(arCamera, hintText, OnCardScanned, stage.PlaceOnCard);
                enabled = false;
            }
#endif
        }

        // Called by the Try again button.
        public void TryAgain()
        {
            problemPanel.SetActive(false);
            session.enabled = false;
            session.enabled = true;
        }

        private void Update()
        {
            if (problemPanel.activeSelf) return;

            // Unity turns the session off when the phone does not support ARCore, or when
            // Google Play Services for AR was not installed.
            if (session.subsystem == null || !session.enabled)
            {
                problemPanel.SetActive(true);
                return;
            }

            if (!session.subsystem.running)
            {
                hintText.text = "Starting the AR camera...";
                return;
            }

            // These wait for the session, so nothing AR runs on a phone without ARCore.
            if (!cameraManager.enabled) cameraManager.enabled = true;
            if (!imageManager.enabled) imageManager.enabled = true;

            FindCard();
            ShowHint();
        }

        private void FindCard()
        {
            ARTrackedImage best = GetCardNearAim();
            if (best == null || best == current || !CanSwitchTo(best))
            {
                candidate = null;
            }
            else
            {
                // Wait a moment, so the lesson does not jump when the camera passes over another card.
                if (best != candidate) candidateTime = 0f;
                candidate = best;
                candidateTime += Time.deltaTime;
                if (current == null || candidateTime >= SwitchSeconds)
                {
                    current = best;
                    candidate = null;
                    stage.LeaveCard();
                    OnCardScanned(best.referenceImage.name);
                }
            }

            if (IsSeen(current)) stage.PlaceOnCard(current.transform.position, current.transform.rotation, current.size.x);
        }

        private ARTrackedImage GetCardNearAim()
        {
            ARTrackedImage best = null;
            float bestDistance = float.MaxValue;
            foreach (ARTrackedImage card in imageManager.trackables)
            {
                if (!IsSeen(card)) continue;
                Vector3 point = arCamera.WorldToViewportPoint(card.transform.position);
                if (point.z <= 0f || point.x < 0f || point.x > 1f || point.y < 0f || point.y > 1f) continue;

                float distance = Vector2.Distance(point, AimPoint);
                if (distance >= bestDistance) continue;
                best = card;
                bestDistance = distance;
            }
            return best;
        }

        // The card size is 0 until ARCore has measured the card.
        private static bool IsSeen(ARTrackedImage card)
        {
            return card != null && card.trackingState == TrackingState.Tracking && card.size.x > 0.01f;
        }

        // Another card must not interrupt a student who is in the middle of assembling.
        private bool CanSwitchTo(ARTrackedImage card)
        {
            return current == null || !lesson.IsBuilding || card.referenceImage.name == BuildCard;
        }

        private void OnCardScanned(string cardName)
        {
            if (lesson.IsBuilding) return;
            if (cardName == BuildCard) lesson.ShowAssemble();
            else if (Enum.TryParse(cardName, out PartId id)) lesson.ShowPart(id);
        }

        private void ShowHint()
        {
            if (!HasCameraPermission())
                hintText.text = "Allow the camera for CircuitBound in the phone's settings.";
            else if (current == null)
                hintText.text = "Point the camera at an AR card and move slowly";
            else
                hintText.text = "Drag: rotate  |  Pinch: resize  |  Two fingers: move";
        }

        private static bool HasCameraPermission()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            return UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Camera);
#else
            return true;
#endif
        }
    }
}
