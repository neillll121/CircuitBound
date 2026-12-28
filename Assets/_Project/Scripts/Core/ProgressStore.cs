using CircuitBound.UI;
using UnityEngine;

namespace CircuitBound.Core
{
    public enum LearningModule { PCAssembly, FileSharing, NetworkSim }

    public enum Activity
    {
        Parts, Assembly, Disassembly,       // PC Assembly
        Topics, PeerToPeer, SharedServer,   // File Sharing. Network Simulation uses Topics too.
        BuildNetwork, Troubleshoot          // Network Simulation
    }

    // Saves and reads learning progress on this phone.
    // Every key includes the student ID, so students who share a phone keep separate progress.
    // Logging out does not delete it.
    public static class ProgressStore
    {
        public static bool IsDone(LearningModule module, Activity activity)
        {
            return PlayerPrefs.GetInt(Key(module, activity + ".Done"), 0) == 1;
        }

        public static void MarkDone(LearningModule module, Activity activity)
        {
            if (IsDone(module, activity)) return;
            PlayerPrefs.SetInt(Key(module, activity + ".Done"), 1);
            PlayerPrefs.Save();
        }

        // Marks the activity as done and keeps the fastest time, in seconds.
        public static void SaveTime(LearningModule module, Activity activity, float seconds)
        {
            int time = Mathf.Max(1, Mathf.RoundToInt(seconds));
            int best = GetBestTime(module, activity);
            if (best == 0 || time < best) PlayerPrefs.SetInt(Key(module, activity + ".BestTime"), time);
            PlayerPrefs.SetInt(Key(module, activity + ".Done"), 1);
            PlayerPrefs.Save();
        }

        // 0 means there is no saved time yet.
        public static int GetBestTime(LearningModule module, Activity activity)
        {
            return PlayerPrefs.GetInt(Key(module, activity + ".BestTime"), 0);
        }

        public static void SaveQuiz(LearningModule module, int score, int total)
        {
            if (GetQuizAttempts(module) == 0 || score > GetBestScore(module))
            {
                PlayerPrefs.SetInt(Key(module, "Quiz.Best"), score);
            }
            PlayerPrefs.SetInt(Key(module, "Quiz.Total"), total);
            PlayerPrefs.SetInt(Key(module, "Quiz.Attempts"), GetQuizAttempts(module) + 1);
            PlayerPrefs.Save();
        }

        public static int GetBestScore(LearningModule module)
        {
            return PlayerPrefs.GetInt(Key(module, "Quiz.Best"), 0);
        }

        public static int GetQuizTotal(LearningModule module)
        {
            return PlayerPrefs.GetInt(Key(module, "Quiz.Total"), 0);
        }

        public static int GetQuizAttempts(LearningModule module)
        {
            return PlayerPrefs.GetInt(Key(module, "Quiz.Attempts"), 0);
        }

        private static string Key(LearningModule module, string item)
        {
            string studentId = PlayerPrefs.GetString(LoginManager.IdKey, "guest").ToUpperInvariant();
            return "Progress." + studentId + "." + module + "." + item;
        }
    }
}
