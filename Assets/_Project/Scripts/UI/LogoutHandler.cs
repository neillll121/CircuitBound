using UnityEngine;
using UnityEngine.SceneManagement;

namespace CircuitBound.UI
{
    // Clears the saved student details and returns to the Login screen.
    public class LogoutHandler : MonoBehaviour
    {
        [SerializeField] private string loginScene = "Login";

        public void Logout()
        {
            PlayerPrefs.DeleteKey(LoginManager.NameKey);
            PlayerPrefs.DeleteKey(LoginManager.IdKey);
            PlayerPrefs.Save();

            SceneManager.LoadScene(loginScene);
        }
    }
}