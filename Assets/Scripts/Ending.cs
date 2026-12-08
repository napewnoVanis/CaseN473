using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Ending : MonoBehaviour
{
    [SerializeField] EndChoice choice;
    [SerializeField] GameObject blackscreen;
    [SerializeField] Vector3 position;
    AudioSource audioSource;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }
    private void OnTriggerEnter(Collider other) 
    {
        if(other.tag == "Player" && !choice.IsCorrect())
        {
            audioSource.Play();
            blackscreen.SetActive(true);
            other.transform.position = position;
            Invoke("Menu", 3f);
        }
    }
    void Menu()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible= true;
        Inventory.Clear();
        Inventory.LastSave = null;
        SceneManager.LoadScene(0);
    }
}
