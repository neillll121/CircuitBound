using CircuitBound.Core;
using TMPro;
using UnityEngine;

namespace CircuitBound.UI
{
    // Shows the saved progress of the student who is logged in.
    public class ProgressScreen : MonoBehaviour
    {
        [SerializeField] private TMP_Text studentText;
        [SerializeField] private TMP_Text percentText;
        [SerializeField] private RectTransform progressFill;
        [SerializeField] private TMP_Text detailsText;

        private const LearningModule Module = LearningModule.PCAssembly;

        private void Start()
        {
            string studentName = PlayerPrefs.GetString(LoginManager.NameKey, "Guest");
            string studentId = PlayerPrefs.GetString(LoginManager.IdKey, "not logged in");
            // noparse shows the name exactly as typed, even if it contains < or >.
            studentText.text = "<noparse>" + studentName + "\n" + studentId + "</noparse>";

            bool quizTaken = ProgressStore.GetQuizAttempts(Module) > 0;
            int done = 0;
            if (ProgressStore.IsDone(Module, Activity.Parts)) done++;
            if (ProgressStore.IsDone(Module, Activity.Assembly)) done++;
            if (ProgressStore.IsDone(Module, Activity.Disassembly)) done++;
            if (quizTaken) done++;

            float amount = done / 4f;
            percentText.text = Mathf.RoundToInt(amount * 100f) + "%";
            progressFill.anchorMax = new Vector2(amount, 1f);

            detailsText.text =
                "Learn the parts: " + (ProgressStore.IsDone(Module, Activity.Parts) ? "Done" : "Not finished")
                + "\nAssembly: " + Describe(Activity.Assembly)
                + "\nDisassembly: " + Describe(Activity.Disassembly)
                + "\nQuiz: " + (quizTaken ? DescribeQuiz() : "Not taken");
        }

        private static string Describe(Activity activity)
        {
            if (!ProgressStore.IsDone(Module, activity)) return "Not finished";
            int seconds = ProgressStore.GetBestTime(Module, activity);
            return "Done, best time " + seconds / 60 + " min " + seconds % 60 + " s";
        }

        private static string DescribeQuiz()
        {
            int attempts = ProgressStore.GetQuizAttempts(Module);
            return "Best score " + ProgressStore.GetBestScore(Module) + " out of " + ProgressStore.GetQuizTotal(Module)
                + ", " + attempts + (attempts == 1 ? " attempt" : " attempts");
        }
    }
}
