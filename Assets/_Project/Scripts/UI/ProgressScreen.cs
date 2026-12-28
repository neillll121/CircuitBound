using System;
using CircuitBound.Core;
using TMPro;
using UnityEngine;

namespace CircuitBound.UI
{
    // Shows the saved progress of the student who is logged in.
    public class ProgressScreen : MonoBehaviour
    {
        // The parts of the screen that show the progress of one module.
        [Serializable]
        private class ModuleCard
        {
            public TMP_Text percentText;
            public RectTransform progressFill;
            public TMP_Text detailsText;
        }

        [SerializeField] private TMP_Text studentText;
        [SerializeField] private ModuleCard pcAssembly;
        [SerializeField] private ModuleCard fileSharing;
        [SerializeField] private ModuleCard networkSim;

        private void Start()
        {
            string studentName = PlayerPrefs.GetString(LoginManager.NameKey, "Guest");
            string studentId = PlayerPrefs.GetString(LoginManager.IdKey, "not logged in");
            // noparse shows the name exactly as typed, even if it contains < or >.
            studentText.text = "<noparse>" + studentName + "\n" + studentId + "</noparse>";

            ShowModule(pcAssembly, LearningModule.PCAssembly,
                "Learn the parts", Activity.Parts, "Assembly", Activity.Assembly, "Disassembly", Activity.Disassembly);
            ShowModule(fileSharing, LearningModule.FileSharing,
                "Learn the topics", Activity.Topics, "Peer-to-peer", Activity.PeerToPeer, "Shared server", Activity.SharedServer);
            ShowModule(networkSim, LearningModule.NetworkSim,
                "Learn the topics", Activity.Topics, "Build a network", Activity.BuildNetwork, "Troubleshooting", Activity.Troubleshoot);
        }

        // Every module has one lesson, two timed activities and a quiz.
        private static void ShowModule(ModuleCard card, LearningModule module,
            string lessonName, Activity lesson, string firstName, Activity first, string secondName, Activity second)
        {
            bool quizTaken = ProgressStore.GetQuizAttempts(module) > 0;
            int done = 0;
            if (ProgressStore.IsDone(module, lesson)) done++;
            if (ProgressStore.IsDone(module, first)) done++;
            if (ProgressStore.IsDone(module, second)) done++;
            if (quizTaken) done++;

            float amount = done / 4f;
            card.percentText.text = Mathf.RoundToInt(amount * 100f) + "%";
            card.progressFill.anchorMax = new Vector2(amount, 1f);

            card.detailsText.text =
                lessonName + ": " + (ProgressStore.IsDone(module, lesson) ? "Done" : "Not finished")
                + "\n" + firstName + ": " + Describe(module, first)
                + "\n" + secondName + ": " + Describe(module, second)
                + "\nQuiz: " + (quizTaken ? DescribeQuiz(module) : "Not taken");
        }

        private static string Describe(LearningModule module, Activity activity)
        {
            if (!ProgressStore.IsDone(module, activity)) return "Not finished";
            int seconds = ProgressStore.GetBestTime(module, activity);
            return "Done, best time " + seconds / 60 + " min " + seconds % 60 + " s";
        }

        private static string DescribeQuiz(LearningModule module)
        {
            int attempts = ProgressStore.GetQuizAttempts(module);
            return "Best score " + ProgressStore.GetBestScore(module) + " out of " + ProgressStore.GetQuizTotal(module)
                + ", " + attempts + (attempts == 1 ? " attempt" : " attempts");
        }
    }
}
