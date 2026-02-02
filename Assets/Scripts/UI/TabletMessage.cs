using UnityEngine;

[CreateAssetMenu(menuName = "Data/Tablet Message")]
public class TabletMessage : ScriptableObject
{
    public string messageTitle;
    public string senderName;
    [TextArea(3, 10)]
    public string messageBody;
}
