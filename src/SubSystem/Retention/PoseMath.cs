using UnityEngine;
using Pose = UnityEngine.Pose;

namespace StanceOverhaul.SubSystem.Retention
{
    internal static class PoseMath
    {
        public static Pose Lerp(Pose from, Pose to, float t)
        {
            return new Pose(Vector3.Lerp(from.position, to.position, t), Quaternion.Slerp(from.rotation, to.rotation, t));
        }

        // child is relative to parent
        public static Pose Combine(Pose parent, Pose child)
        {
            return new Pose(parent.position + parent.rotation * child.position, parent.rotation * child.rotation);
        }

        public static Pose RelativeTo(Pose parent, Pose pose)
        {
            Quaternion inverse = Quaternion.Inverse(parent.rotation);
            return new Pose(inverse * (pose.position - parent.position), inverse * pose.rotation);
        }

        public static Pose Of(Transform transform)
        {
            return new Pose(transform.position, transform.rotation);
        }

        // axis * degrees, springs can't use euler angles because those wrap
        public static Vector3 ToTurn(Quaternion rotation)
        {
            rotation.ToAngleAxis(out float angle, out Vector3 axis);
            if (angle > 180f)
                angle -= 360f;
            // no usable axis without a rotation
            return Mathf.Abs(angle) < 0.001f ? Vector3.zero : axis * angle;
        }

        public static Quaternion FromTurn(Vector3 turn)
        {
            return Quaternion.AngleAxis(turn.magnitude, turn);
        }
    }
}
