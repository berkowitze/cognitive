using UnityEditor;
using UnityEngine;

public static class GizmoUtil
{
#if UNITY_EDITOR
    public static void DrawWireCapsule(Vector3 pos1, Vector3 pos2, float radius, Color _color = default)
    {
        if (_color != default) Handles.color = _color;

        var forward = pos2 - pos1;
        var _rot = Quaternion.LookRotation(forward);
        var pointOffset = radius / 2f;
        var length = forward.magnitude;
        var center2 = new Vector3(0f, 0, length);

        Matrix4x4 angleMatrix = Matrix4x4.TRS(pos1, _rot, Handles.matrix.lossyScale);

        using (new Handles.DrawingScope(angleMatrix))
        {
            Handles.DrawWireDisc(Vector3.zero, Vector3.forward, radius);
            Handles.DrawWireArc(Vector3.zero, Vector3.up, Vector3.left * pointOffset, -180f, radius);
            Handles.DrawWireArc(Vector3.zero, Vector3.left, Vector3.down * pointOffset, -180f, radius);
            Handles.DrawWireDisc(center2, Vector3.forward, radius);
            Handles.DrawWireArc(center2, Vector3.up, Vector3.right * pointOffset, -180f, radius);
            Handles.DrawWireArc(center2, Vector3.left, Vector3.up * pointOffset, -180f, radius);

            DrawLine(radius, 0f, length);
            DrawLine(-radius, 0f, length);
            DrawLine(0f, radius, length);
            DrawLine(0f, -radius, length);
        }
    }


    private static void DrawLine(float arg1, float arg2, float forward)
    {
        Handles.DrawLine(new Vector3(arg1, arg2, 0f), new Vector3(arg1, arg2, forward));
    }
#endif
}