using System.Collections.Generic;
using CircuitBound.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CircuitBound.Quiz
{
    // Runs a multiple choice quiz and saves the score. Any module can use it.
    public class QuizManager : MonoBehaviour
    {
        [SerializeField] private LearningModule module;
        [SerializeField] private GameObject panel;

        [Header("Texts")]
        [SerializeField] private TMP_Text progressText;
        [SerializeField] private TMP_Text questionText;
        [SerializeField] private TMP_Text feedbackText;
        [SerializeField] private TMP_Text resultText;
        [SerializeField] private TMP_Text nextText;

        [Header("Buttons")]
        [SerializeField] private Button nextButton;
        [SerializeField] private Image[] choiceImages;
        [SerializeField] private TMP_Text[] choiceTexts;

        [Header("Look")]
        [SerializeField] private Color normalColor = new Color(0.165f, 0.365f, 0.69f);
        [SerializeField] private Color correctColor = new Color(0.12f, 0.5f, 0.32f);
        [SerializeField] private Color wrongColor = new Color(0.698f, 0.227f, 0.282f);

        private readonly List<string> topicsToReview = new List<string>();
        private QuizQuestion[] questions;
        private int[] choiceOrder;      // choiceOrder[button] is the choice shown on that button.
        private int index;
        private int score;
        private bool answered;
        private bool showingResult;

        // ---------- Called by the buttons ----------

        public void Open()
        {
            panel.SetActive(true);
            questions = (QuizQuestion[])QuizLibrary.GetQuestions(module).Clone();
            Shuffle(questions);
            topicsToReview.Clear();
            index = 0;
            score = 0;
            ShowQuestion();
        }

        public void Close()
        {
            panel.SetActive(false);
        }

        public void Answer(int button)
        {
            if (answered || showingResult) return;
            answered = true;

            QuizQuestion question = questions[index];
            bool correct = choiceOrder[button] == 0;
            if (correct) score++;
            else if (!topicsToReview.Contains(question.Topic)) topicsToReview.Add(question.Topic);

            for (int i = 0; i < choiceImages.Length; i++)
            {
                if (choiceOrder[i] == 0) choiceImages[i].color = correctColor;
                else if (i == button) choiceImages[i].color = wrongColor;
            }

            feedbackText.text = (correct ? "<b>Correct!</b> " : "<b>Not quite.</b> ") + question.Explanation;
            nextText.text = index == questions.Length - 1 ? "See my score" : "Next question";
            nextButton.interactable = true;
        }

        public void OnNext()
        {
            if (showingResult)
            {
                Open();
            }
            else if (answered)
            {
                index++;
                if (index < questions.Length) ShowQuestion();
                else ShowResult();
            }
        }

        // ---------- Screens ----------

        private void ShowQuestion()
        {
            answered = false;
            showingResult = false;
            QuizQuestion question = questions[index];
            choiceOrder = new[] { 0, 1, 2, 3 };
            Shuffle(choiceOrder);

            progressText.text = "Question " + (index + 1) + " of " + questions.Length;
            questionText.text = question.Question;
            feedbackText.text = "";
            resultText.text = "";
            nextText.text = "Next question";
            nextButton.interactable = false;

            for (int i = 0; i < choiceImages.Length; i++)
            {
                choiceImages[i].gameObject.SetActive(true);
                choiceImages[i].color = normalColor;
                choiceTexts[i].text = question.Choices[choiceOrder[i]];
            }
        }

        private void ShowResult()
        {
            showingResult = true;
            ProgressStore.SaveQuiz(module, score, questions.Length);

            foreach (Image image in choiceImages) image.gameObject.SetActive(false);
            progressText.text = "Quiz finished";
            questionText.text = "You got " + score + " out of " + questions.Length + ".";
            feedbackText.text = "";
            resultText.text = "Best score: " + ProgressStore.GetBestScore(module) + " out of " + questions.Length
                + "\nAttempts: " + ProgressStore.GetQuizAttempts(module) + "\n\n"
                + (topicsToReview.Count == 0
                    ? "Excellent. You answered everything correctly."
                    : "Review these topics: " + string.Join(", ", topicsToReview) + ".");
            nextText.text = "Try again";
            nextButton.interactable = true;
        }

        private static void Shuffle<T>(T[] items)
        {
            for (int i = items.Length - 1; i > 0; i--)
            {
                int other = Random.Range(0, i + 1);
                T item = items[i];
                items[i] = items[other];
                items[other] = item;
            }
        }
    }
}
