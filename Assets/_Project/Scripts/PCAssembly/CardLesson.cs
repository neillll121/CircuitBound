using UnityEngine;

namespace CircuitBound.PCAssembly
{
    // A lesson that AR cards can open. Every module's manager is one, so all modules share the same scanner.
    public abstract class CardLesson : MonoBehaviour
    {
        // The names of all the cards of this lesson. They match the picture files in Art/ARCards.
        public abstract string[] Cards { get; }

        // The card of the activity in progress. Empty while the student is only learning.
        public abstract string ActivityCard { get; }

        // Opens the page or the activity of a scanned card.
        public abstract void OpenCard(string card);
    }
}
