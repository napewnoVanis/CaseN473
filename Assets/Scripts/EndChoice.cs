using UnityEngine;
using UnityEngine.Localization;

public class EndChoice : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource startSource;
    [SerializeField] private AudioSource endSource;

    [Header("Localized Audio")]
    [SerializeField] private LocalizedAudioClip startClip;
    [SerializeField] private LocalizedAudioClip endClip;

    [SerializeField] private Animator animator;

    private bool correct = false;
    private bool used = false;

    public void SetCorrect(bool b)
    {
        correct = b;
    }

    public bool IsCorrect()
    {
        return correct;
    }

    public void Close()
    {
        if (startSource.isPlaying)
            startSource.Stop();

        endSource.clip = endClip.LoadAsset();
        endSource.Play();

        gameObject.SetActive(false);

        Pause.Resume(false);
        Exit();
    }

    public void Repeat()
    {
        if (startSource.isPlaying)
            startSource.Stop();

        startSource.clip = startClip.LoadAsset();
        startSource.Play();
    }

    public void OpenInventory()
    {
        if (startSource.isPlaying)
            startSource.Stop();

        Pause.Resume(false);
        Inventory.Open();

        GameObject.FindObjectOfType<ReturnToEndChoice>(true)
            .gameObject.SetActive(true);

        gameObject.SetActive(false);
    }

    public void Exit()
    {
        animator.SetBool("Open", true);

        GameObject.FindGameObjectWithTag("end").tag = "Untagged";

        used = true;
    }

    public bool IsUsed()
    {
        return used;
    }
}