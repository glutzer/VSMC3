using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using System.Runtime.InteropServices;

namespace VSMC3;

[StructLayout(LayoutKind.Explicit, Size = 256)]
public struct ModelCreatorGlobals
{
    [FieldOffset(0)]
    public Matrix4 originViewMatrix;

    [FieldOffset(64)]
    public Matrix4 perspectiveMatrix;

    [FieldOffset(128)]
    public Matrix4 perspectiveViewMatrix;

    [FieldOffset(192)]
    public float zNear;

    [FieldOffset(196)]
    public float zFar;

    public ModelCreatorGlobals(Matrix4 originViewMatrix, Matrix4 perspectiveMatrix)
    {
        this.originViewMatrix = originViewMatrix;
        this.perspectiveMatrix = perspectiveMatrix;
        perspectiveViewMatrix = originViewMatrix * perspectiveMatrix;
    }
}

/// <summary>
/// Renders model, keeps track of model data.
/// </summary>
public class ModelCreatorController
{
    private const int FOV = 90;
    private readonly UboHandle<ModelCreatorGlobals> modelCreatorGlobals = new(BufferUsageHint.StreamDraw);
    public ModelCamera Camera { get; } = new();

    private int width;
    private int height;

    public ModelCreatorController()
    {
        modelCreatorGlobals.BufferData(new ModelCreatorGlobals());
    }

    public void Render(float dt, ShaderGui shader, int width, int height)
    {
        this.width = width;
        this.height = height;

        // Setup rendering.
        RenderTools.EnableDepthTest();
        Camera.UpdatePosition(dt);

        Matrix4 projectionMatrix = Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(FOV), width / (float)height, 0.01f, 100f);
        Matrix4 viewMatrix = Camera.OriginViewMatrix;
        modelCreatorGlobals.UpdateData(new ModelCreatorGlobals(viewMatrix, projectionMatrix) { zNear = 0.01f, zFar = 100f });
        UboRegistry.SetUbo("modelCreatorGlobals", modelCreatorGlobals);

        // Render everything.
        //RenderReferenceCube(dt);
        //RenderModels(dt);

        // Setup previous gui rendering.
        RenderTools.DisableDepthTest();
        shader.Use();
    }

    public void RenderReferenceCube(float dt)
    {
        NuttyShader gridShader = NuttyShaderRegistry.Get("vsmcgrid");
        gridShader.Use();
    }

    public void RenderModels(float dt)
    {
        NuttyShader cubeShader = NuttyShaderRegistry.Get("vsmccube");
        cubeShader.Use();
    }
}