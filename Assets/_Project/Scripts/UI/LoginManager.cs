using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CircuitBound.UI
{
    // Checks the name and student ID, saves them on the phone, then opens the main menu.
    public class LoginManager : MonoBehaviour
    {
        public const string NameKey = "StudentName";
        public const string IdKey = "StudentId";

        [SerializeField] private TMP_InputField nameInput;
        [SerializeField] private TMP_InputField studentIdInput;
        [SerializeField] private TMP_Text errorText;
        [SerializeField] private string nextScene = "MainMenu";

        // Letters, numbers and dashes, 5 to 20 characters (e.g. 22-0123-456).
        private static readonly Regex IdPattern = new Regex(@"^[A-Za-z0-9-]{5,20}$");

        private void Start()
        {
            errorText.text = "";

            // If the student logged in before, fill in their details for them.
            if (PlayerPrefs.HasKey(NameKey) && PlayerPrefs.HasKey(IdKey))
            {
                nameInput.text = PlayerPrefs.GetString(NameKey);
                studentIdInput.text = PlayerPrefs.GetString(IdKey);
            }
        }

        // Called by the Continue button.
        public void OnContinue()
        {
            string studentName = nameInput.text.Trim();
            string studentId = studentIdInput.text.Trim();

            if (studentName.Length < 2)
            {
                errorText.text = "Please enter your full name.";
                return;
            }

            if (!IdPattern.IsMatch(studentId))
            {
                errorText.text = "Enter a valid student ID (letters, numbers or dashes).";
                return;
            }

            PlayerPrefs.SetString(NameKey, studentName);
            PlayerPrefs.SetString(IdKey, studentId);
            PlayerPrefs.Save();

            SceneManager.LoadScene(nextScene);
        }
    }
}