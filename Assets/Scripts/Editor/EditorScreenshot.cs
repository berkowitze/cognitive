using System;
using UnityEditor;
using UnityEngine;

public class EditorScreenshot
{
  [MenuItem("Tools/Take Screenshot %#o")] // Ctrl/Cmd + Shift + O
  static void TakeScreenshot()
  {
    string filename = DateTime.Now.ToString("yyyyMMddHHmmss");
    string path = $"{Application.dataPath}/../../Screenshots/{filename}.png";
    ScreenCapture.CaptureScreenshot(path);
    Debug.Log($"Saved screenshot to {path}");
  }
}
