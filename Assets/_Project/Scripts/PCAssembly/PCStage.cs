using System;
using UnityEngine;

namespace CircuitBound.PCAssembly
{
    // The place where the 3D parts are shown. The lesson works the same on every stage:
    // PCStageView shows the parts on the screen, ARStageView shows them on a scanned AR card.
    public abstract class PCStage : MonoBehaviour
    {
        public event Action<PCPart> PartTapped;

        // Gives the stage the object that holds every part.
        public virtual void Attach(Transform pc)
        {
        }

        // Shows the area around the focus point. The parts turn slowly when spin is true.
        public abstract void LookAt(Vector3 focus, float distance, bool spin);

        protected void TapPart(Camera view, Vector2 screenPosition)
        {
            Ray ray = view.ScreenPointToRay(screenPosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                PartTapped?.Invoke(hit.collider.GetComponentInParent<PCPart>());
            }
        }
    }
}
