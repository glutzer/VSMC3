using OpenTK.Mathematics;
using System;
using System.Runtime.CompilerServices;

namespace VSMC3;

[Flags]
public enum CameraControls
{
    None,
    Forward,
    Backward,
    Left,
    Right,
    Up,
    Down
}

public class ModelCamera
{
    /// <summary>
    /// Vector the camera is pointing towards.
    /// </summary>
    public Vector3 Forward { get; private set; }

    /// <summary>
    /// Vector representing which is up from the camera.
    /// </summary>
    public Vector3 Up { get; set; }

    /// <summary>
    /// Absolute world position, for calculating relative matrices.
    /// </summary>
    public Vector3 Position { get; private set; }

    public float Pitch { get; set; }
    public float Yaw { get; set; }
    public float Roll { get; set; }

    /// <summary>
    /// Camera matrix, with position offset.
    /// </summary>
    public Matrix4 ViewMatrix { get; private set; }

    /// <summary>
    /// Matrix with only rotation.
    /// </summary>
    public Matrix4 OriginViewMatrix { get; private set; }

    /// <summary>
    /// Position the camera will hover around.
    /// </summary>
    public Vector3 HoverPosition { get; set; }

    /// <summary>
    /// How much the camera will hover from the origin point.
    /// </summary>
    public float HoverDistance { get; set; } = 1.5f;

    public bool Grabbed { get; set; }

    public int LastMouseDeltaX { get; set; }
    public int LastMouseDeltaY { get; set; }

    public CameraControls Controls { get; set; } = CameraControls.None;

    public const float CAMERA_SPEED = 1f;

    /// <summary>
    /// In the before render stage, update the camera's position.
    /// Moves and rotates based on opentk input.
    /// </summary>
    public void UpdatePosition(float dt)
    {
        if (Grabbed)
        {
            Vector2 delta = new(LastMouseDeltaX, LastMouseDeltaY);

            Yaw += delta.X * 0.1f;
            Yaw %= 360f;

            Pitch -= delta.Y * 0.1f;
            Pitch %= 360f;

            Pitch = Math.Clamp(Pitch, -89f, 89f);

            LastMouseDeltaX = 0;
            LastMouseDeltaY = 0;

            Vector3 lookVector = GetLookVector();

            if (Controls.HasFlag(CameraControls.Forward))
            {
                HoverPosition += lookVector * CAMERA_SPEED * dt;
            }

            if (Controls.HasFlag(CameraControls.Backward))
            {
                HoverPosition -= lookVector * CAMERA_SPEED * dt;
            }

            Vector3 rightVector = Vector3.Cross(lookVector, new Vector3(0f, 1f, 0f)).Normalized();

            if (Controls.HasFlag(CameraControls.Left))
            {
                HoverPosition -= rightVector * CAMERA_SPEED * dt;
            }

            if (Controls.HasFlag(CameraControls.Right))
            {
                HoverPosition += rightVector * CAMERA_SPEED * dt;
            }

            if (Controls.HasFlag(CameraControls.Up))
            {
                HoverPosition += new Vector3(0f, 1f, 0f) * CAMERA_SPEED * dt;
            }

            if (Controls.HasFlag(CameraControls.Down))
            {
                HoverPosition -= new Vector3(0f, 1f, 0f) * CAMERA_SPEED * dt;
            }
        }

        // Calculate facing from pitch/yaw.
        Vector3 frontNormal;
        frontNormal.X = MathF.Cos(Pitch.ToRadians()) * MathF.Cos(Yaw.ToRadians());
        frontNormal.Y = MathF.Sin(Pitch.ToRadians());
        frontNormal.Z = MathF.Cos(Pitch.ToRadians()) * MathF.Sin(Yaw.ToRadians());
        frontNormal = frontNormal.Normalized();
        Vector3 upNormal = new(0f, 1f, 0f);

        Position = HoverPosition;

        Quaternion rollQuaternion = Quaternion.FromAxisAngle(frontNormal, Roll.ToRadians());

        // Same thing?
        //upNormal *= rollQuaternion;
        upNormal = Vector3.Transform(upNormal, rollQuaternion);

        ViewMatrix = Matrix4.LookAt(Position, Position + frontNormal, upNormal);
        OriginViewMatrix = Matrix4.LookAt(Vector3.Zero, frontNormal, upNormal);

        Forward = frontNormal;
        Up = upNormal;
    }

    /// <summary>
    /// Get the vector which the camera is looking at.
    /// </summary>
    public Vector3 GetLookVector()
    {
        Vector3 front;
        front.X = MathF.Cos(Pitch.ToRadians()) * MathF.Cos(Yaw.ToRadians());
        front.Y = MathF.Sin(Pitch.ToRadians());
        front.Z = MathF.Cos(Pitch.ToRadians()) * MathF.Sin(Yaw.ToRadians());

        return front.Normalized();
    }

    /// <summary>
    /// Get all vectors for frustum calculation.
    /// </summary>
    public void GetVectors(out Vector3 front, out Vector3 right, out Vector3 up)
    {
        front.X = MathF.Cos(Pitch.ToRadians()) * MathF.Cos(Yaw.ToRadians());
        front.Y = MathF.Sin(Pitch.ToRadians());
        front.Z = MathF.Cos(Pitch.ToRadians()) * MathF.Sin(Yaw.ToRadians());
        front = front.Normalized();

        up = new Vector3(0f, 1f, 0f);

        Quaternion rollQuaternion = Quaternion.FromAxisAngle(front, Roll.ToRadians());

        // Same thing?
        //up *= rollQuaternion;
        up = Vector3.Transform(up, rollQuaternion);

        right = Vector3.Cross(front, up).Normalized();

        up = Vector3.Cross(right, front).Normalized(); // Recalculate up to ensure orthogonality.
    }
}

public static class FloatExtensions
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float ToRadians(this float degrees)
    {
        return degrees * MathF.PI / 180f;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float ToDegrees(this float radians)
    {
        return radians * 180f / MathF.PI;
    }
}