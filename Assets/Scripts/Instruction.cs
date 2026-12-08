using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Video;

public class Instruction : MonoBehaviour
{
    [SerializeField] private LocalizedString title;
    [SerializeField] private LocalizedString text;

    [SerializeField] private VideoClip video;
    [SerializeField] private float deactivateTime = 5f;

    private InstructionUI instruction;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        GetComponent<BoxCollider>().enabled = false;

        text.Arguments = new object[]
        {
            Binds.GetLocalizationArgs()
        };

        string localizedText = text.GetLocalizedString();
        string localizedTitle = title.GetLocalizedString();

        instruction.Activate(
            video,
            localizedText,
            localizedTitle,
            this
        );
    }

    public void Activate()
    {
        Invoke(nameof(ColliderOn), deactivateTime);
    }

    private void ColliderOn()
    {
        GetComponent<BoxCollider>().enabled = true;
    }

    public void SetInstruction(InstructionUI instruction)
    {
        this.instruction = instruction;
    }
}