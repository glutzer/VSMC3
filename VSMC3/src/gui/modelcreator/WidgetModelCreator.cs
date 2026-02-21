using OpenTK.Graphics.OpenGL4;
using Vintagestory.API.Client;

namespace VSMC3;

public class WidgetModelCreator : Widget
{
    private FboHandle? modelCreatorFbo;
    private readonly ModelCreatorController controller;

    public WidgetModelCreator(Widget parent, Gui gui, ModelCreatorController controller) : base(parent, gui)
    {
        OnResize += WidgetModelCreator_OnResize;
        this.controller = controller;
    }

    private void WidgetModelCreator_OnResize()
    {
        modelCreatorFbo?.Dispose();
        modelCreatorFbo = new FboHandle(Width, Height)
            .AddAttachment(FramebufferAttachment.ColorAttachment0, true)
            .AddAttachment(FramebufferAttachment.DepthAttachment, true);
    }

    public override void OnRender(float dt, ShaderGui shader)
    {
        if (modelCreatorFbo == null) return;

        modelCreatorFbo.Bind(FramebufferTarget.Framebuffer);
        GL.ClearColor(0.5f, 0.5f, 0.5f, 1f);
        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

        // DO ALL MODEL CREATOR RENDERING HERE.
        controller.Render(dt, shader, modelCreatorFbo.Width, modelCreatorFbo.Height);

        // This is the state the gui rendering is in before the new FBO is bound.
        GL.BindFramebuffer(FramebufferTarget.Framebuffer, 0);

        // Render completed FBO texture to the widget.
        shader.BindTexture(modelCreatorFbo[FramebufferAttachment.ColorAttachment0], "tex2d");
        RenderTools.RenderQuad(shader, X, Y, Width, Height);
    }

    public override void RegisterEvents(GuiEvents guiEvents)
    {
        guiEvents.KeyDown += keyEvent =>
        {
            KeyPressed(false, (GlKeys)keyEvent.KeyCode);
        };

        guiEvents.KeyUp += keyEvent =>
        {
            KeyPressed(true, (GlKeys)keyEvent.KeyCode);
        };
    }

    private void KeyPressed(bool up, GlKeys keyCode)
    {
        // Beautiful AI code.
        if (keyCode == GlKeys.W)
        {
            controller.Camera.Controls = up ? controller.Camera.Controls & ~CameraControls.Forward : controller.Camera.Controls | CameraControls.Forward;
        }
        else if (keyCode == GlKeys.S)
        {
            controller.Camera.Controls = up ? controller.Camera.Controls & ~CameraControls.Backward : controller.Camera.Controls | CameraControls.Backward;
        }
        else if (keyCode == GlKeys.A)
        {
            controller.Camera.Controls = up ? controller.Camera.Controls & ~CameraControls.Left : controller.Camera.Controls | CameraControls.Left;
        }
        else if (keyCode == GlKeys.D)
        {
            controller.Camera.Controls = up ? controller.Camera.Controls & ~CameraControls.Right : controller.Camera.Controls | CameraControls.Right;
        }
        else if (keyCode is GlKeys.ShiftLeft or GlKeys.ShiftRight)
        {
            controller.Camera.Controls = up ? controller.Camera.Controls & ~CameraControls.Down : controller.Camera.Controls | CameraControls.Down;
        }
        else if (keyCode == GlKeys.Space)
        {
            controller.Camera.Controls = up ? controller.Camera.Controls & ~CameraControls.Up : controller.Camera.Controls | CameraControls.Up;
        }
    }
}