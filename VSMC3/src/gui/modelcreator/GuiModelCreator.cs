using OpenTK.Mathematics;

namespace VSMC3;

public class GuiModelCreator : Gui
{
    private readonly ModelCreatorController controller;

    public GuiModelCreator(ModelCreatorController controller)
    {
        this.controller = controller;
    }

    public override void PopulateWidgets()
    {
        WidgetSliceBackground bg = new(null, this, VanillaThemes.OutsetTexture, Vector4.One);
        bg.Alignment(Align.Center).Fixed(0, 0, 200, 200);
        AddWidget(bg);

        VanillaThemes.AddTitleBar(bg, "Model Creator");

        WidgetModelCreator modelCreator = new(bg, this, controller);
        modelCreator.Alignment(Align.Center).Percent(0f, 0f, 0.95f, 0.95f);
    }
}