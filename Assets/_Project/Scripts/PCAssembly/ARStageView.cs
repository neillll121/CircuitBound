using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CircuitBound.PCAssembly
{
    // Shows the 3D parts on a scanned AR card.
    // Drag to rotate, pinch to resize, drag with two fingers to move, tap to pick a part.
    [DefaultExecutionOrder(-10)] // Moves the parts before the name tags follow them.
    public class ARStageView : PCStage, IPointerDownHandler, IPointerUpHandler, IDragHandler, IPointerClickHandler
    {
        [SerializeField] private Camera arCamera;
        [SerializeField] private float modelSize = 2f;      // Bigger number, bigger model.
        [SerializeField] private float hoverHeight = 0.29f; // Space between the card and the middle of the model.
        [SerializeField] private float rotateSpeed = 0.35f;

        private readonly Dictionary<int, Vector2> fingers = new Dictionary<int, Vector2>();
        private Transform pc;
        private Vector3 focus;
        private Vector3 targetFocus;
        private float distance = 9f;
        private float targetDistance = 9f;
        private bool autoSpin;
        private bool showingPart;

        // Changed by the student's fingers.
        private float yaw;
        private float zoom = 1f;
        private Vector3 moved;

        // The scanned card.
        private bool onCard;
        private Vector3 cardPosition;
        private Quaternion cardRotation = Quaternion.identity;
        private float cardWidth;
        private bool standing;

        public override void Attach(Transform newPc)
        {
            pc = newPc;
            pc.gameObject.SetActive(false);
        }

        public override void LookAt(Vector3 newFocus, float newDistance, bool spin)
        {
            targetFocus = newFocus;
            targetDistance = newDistance;

            // Between two assembly steps the model stays the way the student turned it.
            if (spin || showingPart)
            {
                yaw = 0f;
                zoom = 1f;
                moved = Vector3.zero;
                focus = targetFocus;
                distance = targetDistance;
            }
            autoSpin = spin;
            showingPart = spin;
        }

        // Called every frame while the camera sees the card.
        public void PlaceOnCard(Vector3 position, Quaternion rotation, float width)
        {
            if (!onCard)
            {
                onCard = true;
                cardPosition = position;
                cardRotation = rotation;
                cardWidth = width;
                pc.gameObject.SetActive(true);
            }

            float blend = 1f - Mathf.Exp(-12f * Time.deltaTime);
            cardPosition = Vector3.Lerp(cardPosition, position, blend);
            cardRotation = Quaternion.Slerp(cardRotation, rotation, blend);
            cardWidth = Mathf.Lerp(cardWidth, width, blend);

            // A card on a wall or on a computer screen stands up. A card on a table lies flat.
            standing = (rotation * Vector3.up).y < 0.6f;
        }

        // Hides the model until the next card is placed.
        public void LeaveCard()
        {
            onCard = false;
            moved = Vector3.zero;
            zoom = 1f;
            if (pc != null) pc.gameObject.SetActive(false);
        }

        private void LateUpdate()
        {
            if (!onCard) return;

            float blend = 1f - Mathf.Exp(-6f * Time.deltaTime);
            focus = Vector3.Lerp(focus, targetFocus, blend);
            distance = Mathf.Lerp(distance, targetDistance, blend);
            if (autoSpin) yaw += 25f * Time.deltaTime;

            // Same framing as the screen version: a longer distance shows a wider area, so it is drawn smaller.
            float frame = modelSize * cardWidth;
            float scale = frame * zoom / distance;
            Quaternion rotation = ModelBase() * Quaternion.Euler(0f, yaw, 0f);
            // Above a flat card, or in front of a standing card.
            Vector3 hover = (standing ? Vector3.back : Vector3.up) * (hoverHeight * frame * zoom);
            Vector3 center = cardPosition + ModelBase() * (moved + hover);

            pc.localScale = Vector3.one * scale;
            pc.SetPositionAndRotation(center - rotation * (focus * scale), rotation);
        }

        // The model always stands upright: on top of a flat card, or in front of a standing card.
        private Quaternion ModelBase()
        {
            return standing ? cardRotation * Quaternion.LookRotation(Vector3.down, Vector3.forward) : cardRotation;
        }

        // ---------- Fingers ----------

        public void OnPointerDown(PointerEventData eventData)
        {
            fingers[eventData.pointerId] = eventData.position;
            autoSpin = false;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            fingers.Remove(eventData.pointerId);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!onCard) return;

            if (fingers.Count < 2)
            {
                fingers[eventData.pointerId] = eventData.position;
                yaw -= eventData.delta.x * rotateSpeed;
                return;
            }

            float before = FingerDistance();
            fingers[eventData.pointerId] = eventData.position;
            float after = FingerDistance();
            if (before > 1f && after > 1f) zoom = Mathf.Clamp(zoom * after / before, 0.3f, 4f);
            Move(eventData.delta / fingers.Count);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (onCard && !eventData.dragging) TapPart(arCamera, eventData.position);
        }

        // Slides the model sideways and back or forward, following the fingers.
        private void Move(Vector2 pixels)
        {
            Transform view = arCamera.transform;
            float depth = Vector3.Distance(view.position, cardPosition);
            float metersPerPixel = 2f * depth * Mathf.Tan(arCamera.fieldOfView * 0.5f * Mathf.Deg2Rad) / Screen.height;

            Vector3 up = ModelBase() * Vector3.up;
            Vector3 right = Vector3.ProjectOnPlane(view.right, up).normalized;
            Vector3 away = Vector3.Cross(right, up);
            Vector3 step = (right * pixels.x + away * pixels.y) * metersPerPixel;

            moved += Quaternion.Inverse(ModelBase()) * step;
            moved.y = 0f;
            moved = Vector3.ClampMagnitude(moved, cardWidth * 4f);
        }

        private void OnDisable()
        {
            fingers.Clear();
        }

        private float FingerDistance()
        {
            Vector2 first = Vector2.zero;
            int count = 0;
            foreach (Vector2 position in fingers.Values)
            {
                if (count == 1) return Vector2.Distance(first, position);
                first = position;
                count++;
            }
            return 0f;
        }
    }
}
