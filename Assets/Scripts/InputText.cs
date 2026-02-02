using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

/// <summary>
/// Component used for displaying text with input action icons that react to input device type changes.
/// Use <input action="actionName"/> in the text to display the icon for the action.
/// </summary>
[RequireComponent(typeof(TMP_Text))]
[ExecuteInEditMode]
public class InputText : MonoBehaviour
{
    // map of action name to (map of input device type to sprite name)
    private static readonly Dictionary<string, Dictionary<InputDeviceType, string[]>> actionToDeviceToSpriteName = new()
    {
        {
            "interact", new()
            {
                { InputDeviceType.KeyboardMouse, new[] { "f" } },
                { InputDeviceType.XBox, new[] { "xx" } },
                { InputDeviceType.Playstation, new[] { "ps" } },
                { InputDeviceType.Nintendo, new[] { "n" } },
                { InputDeviceType.Unknown, new[] { "f" } }
            }
        }, {
            "move", new()
            {
                { InputDeviceType.KeyboardMouse, new[] { "w", "a", "s", "d" } },
                { InputDeviceType.XBox, new[] { "xx" } },
                { InputDeviceType.Playstation, new[] { "ps" } },
                { InputDeviceType.Nintendo, new[] { "n" } },
                { InputDeviceType.Unknown, new[] { "w" } }
            }
        }, {
            "rotate", new()
            {
                { InputDeviceType.KeyboardMouse, new[] { "r", "+", "mouse" } },
                { InputDeviceType.XBox, new[] { "xx" } },
                { InputDeviceType.Playstation, new[] { "ps" } },
                { InputDeviceType.Nintendo, new[] { "n" } },
                { InputDeviceType.Unknown, new[] { "q", "e" } }
            }
        }, {
            "crouch", new()
            {
                { InputDeviceType.KeyboardMouse, new[] { "ctrl" } },
                { InputDeviceType.XBox, new[] { "xx" } },
                { InputDeviceType.Playstation, new[] { "ps" } },
                { InputDeviceType.Nintendo, new[] { "n" } },
                { InputDeviceType.Unknown, new[] { "ctrl" } }
            }
        }, {
            "jump", new()
            {
                { InputDeviceType.KeyboardMouse, new[] { "space" } },
                { InputDeviceType.XBox, new[] { "xx" } },
                { InputDeviceType.Playstation, new[] { "ps" } },
                { InputDeviceType.Nintendo, new[] { "n" } },
                { InputDeviceType.Unknown, new[] { "space" } }
            }
        }
    };

    private TMP_Text text;
    [SerializeField] private string baseText;
    [SerializeField] private InputDeviceType fallbackInputDeviceType;

    void Start()
    {
        text = GetComponent<TMP_Text>();
        text.text = ResolveText(baseText, fallbackInputDeviceType);
    }

    public void SetInputText(string text)
    {
        baseText = text;
        this.text.text = ResolveText(baseText, fallbackInputDeviceType);
    }

#if !UNITY_EDITOR
    void OnEnable()
    {
        GameManager.Instance.OnInputDeviceTypeChanged.AddListener(OnInputDeviceTypeChanged);
    }

    void OnDisable()
    {
        GameManager.Instance.OnInputDeviceTypeChanged.RemoveListener(OnInputDeviceTypeChanged);
    }
#endif

    void OnInputDeviceTypeChanged(InputDeviceType inputDeviceType)
    {
        text.text = ResolveText(baseText, inputDeviceType);
    }

    void OnValidate()
    {
        if (text == null)
        {
            text = GetComponent<TMP_Text>();
        }
        if (text != null)
        {
            text.text = ResolveText(baseText, fallbackInputDeviceType);
        }
    }

    string ResolveText(string text, InputDeviceType inputDeviceType)
    {
        Regex regex = new("<input action=\"(.*?)\"/>");
        // replace <input action="actionName"> with <sprite name="spriteName"> where spriteName
        // is determined based on actionToDeviceToSpriteName[actionName][inputDeviceType]
        return regex.Replace(text, match =>
        {
            string action = match.Groups[1].Value;
            string[] spriteNames = actionToDeviceToSpriteName[action][inputDeviceType];
            string spriteMarkup = "";
            foreach (string spriteName in spriteNames)
            {
                if (spriteName == "+")
                {
                    spriteMarkup += "+";
                }
                else
                {
                    spriteMarkup += $"<sprite name=\"{spriteName}\"/>";
                }
            }
            return spriteMarkup.Trim();
        });
    }

}
