using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CircuitBound.PCAssembly
{
    // Moves the camera around the 3D parts. Drag to rotate, pinch or scroll to zoom, tap to pick a part.
    public class PCStageView : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler, IScrollHandler, IPointerClickHandler
    {
        [SerializeField] private Camera stageCamera;
        [SerializeField] private float rotateSpeed = 0.25f;
        [SerializeField] private float defaultYaw = 14f;
        [SerializeField] private float defaultPitch = 14f;

        public event Action<PCPart> PartTapped;

        private readonly Dictionary<int, Vector2> fingers = new Dictionary<int, Vector2>();
        private Vector3 focus;
        private Vector3 targetFocus;
        private float distance = 9f;
        private float targetDistance = 9f;
        private float zoom = 1f;
        private float yaw;
        private float pitch;
        private bool autoSpin;
        private bool placed;

        public void LookAt(Vector3 newFocus, float newDistance, bool spin)
        {
            targetFocus = newFocus;
            targetDistance = newDistance;
            zoom = 1f;
            yaw = defaultYaw;
            pitch = defaultPitch;
            autoSpin = spin;

            if (!placed)
            {
                focus = targetFocus;
                distance = targetDistance;
                placed = true;
            }
        }

        private void LateUpdate()
        {
            float blend = 1f - Mathf.Exp(-6f * Time.deltaTime);
            focus = Vector3.Lerp(focus, targetFocus, blend);
            distance = Mathf.Lerp(distance, targetDistance, blend);
            if (autoSpin) yaw += 25f * Time.deltaTime;

            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 position = focus + rotation * new Vector3(0f, 0f, -distance * zoom);
            stageCamera.transform.SetPositionAndRotation(position, rotation);
        }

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
            if (fingers.Count >= 2)
            {
                float before = FingerDistance();
                fingers[eventData.pointerId] = eventData.position;
                float after = FingerDistance();
                if (before > 1f && after > 1f) SetZoom(zoom * before / after);
                return;
            }

            fingers[eventData.pointerId] = eventData.position;
            yaw += eventData.delta.x * rotateSpeed;
            pitch = Mathf.Clamp(pitch - eventData.delta.y * rotateSpeed, -20f, 80f);
        }

        public void OnScroll(PointerEventData eventData)
        {
            SetZoom(zoom * (eventData.scrollDelta.y > 0f ? 0.9f : 1.1f));
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.dragging) return;

            Ray ray = stageCamera.ScreenPointToRay(eventData.position);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                PartTapped?.Invoke(hit.collider.GetComponentInParent<PCPart>());
            }
        }

        private void OnDisable()
        {
            fingers.Clear();
        }

        private void SetZoom(float value)
        {
            zoom = Mathf.Clamp(value, 0.45f, 1.8f);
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
