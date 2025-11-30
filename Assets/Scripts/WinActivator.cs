using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class WinActivator : MonoBehaviour
{
    public GameObject redGem;
    public GameObject orangeGem;
    public GameObject yellowGem;
    public GameObject greenGem;
    public GameObject blueGem;
    public GameObject indigoGem;
    public GameObject violetGem;

    public GameObject winScreen;
    public CharacterMove characterMove;
    public bool triggered = false;

    void Start()
    {
        winScreen.SetActive(false);
    }

    void Update()
    {
        if (!triggered && redGem == null && orangeGem == null && yellowGem == null && greenGem == null && blueGem == null && indigoGem == null && violetGem == null)
        {
            StartCoroutine(ReloadLevelAfterDelay());
        }
    }

    private IEnumerator ReloadLevelAfterDelay()
    {
        yield return new WaitForSeconds(1f);
        triggered = true;
        winScreen.SetActive(true);
        characterMove.enabled = false;
    }
}
