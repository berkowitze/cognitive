using TMPro;
using UnityEngine;

[ExecuteInEditMode]
public class Tablet : MonoBehaviour
{
    [SerializeField] private TabletMessage message;
    [Header("Text Elements")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI senderSidebar;
    [SerializeField] private TextMeshProUGUI senderHeader;
    [SerializeField] private TextMeshProUGUI bodyText;

    private void OnValidate()
    {
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (message == null) return;

        if (titleText != null)
        {
            titleText.text = message.messageTitle;
        }

        if (bodyText != null)
        {
            bodyText.text = message.messageBody;
        }

        if (senderSidebar != null)
        {
            senderSidebar.text = message.senderName;
        }

        if (senderHeader != null)
        {
            senderHeader.text = message.senderName;
        }
    }

    void Awake()
    {
        UpdateUI();
    }
}
