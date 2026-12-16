using UnityEngine;
using UnityEngine.SceneManagement;

namespace CircuitBound.Core
{
    // Loads a scene by its name. Buttons call this from their On Click list.
    public class SceneLoader : MonoBehaviour
    {
        public void LoadScene(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}