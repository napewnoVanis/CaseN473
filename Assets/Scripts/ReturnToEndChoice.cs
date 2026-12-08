using UnityEngine;

public class ReturnToEndChoice : MonoBehaviour
{
    [SerializeField] private GameObject menu;

    public void Return()
    {
        Inventory.Close();

        Pause.PauseGame(false);

        menu.SetActive(true);
        gameObject.SetActive(false);
    }

    public void Open()
    {
        Pause.PauseGame(false);

        menu.SetActive(true);

        GameObject.FindObjectOfType<EndChoice>(true).Repeat();
    }
}