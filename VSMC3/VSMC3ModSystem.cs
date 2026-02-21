global using NutsLib;
using Vintagestory.API.Common;

namespace VSMC3;

public class VSMC3ModSystem : ModSystem
{
    // Dummy for registering mod.
    private GuiModelCreator? guiModelCreator;
    private ModelCreatorController? controller;

    public override void Start(ICoreAPI api)
    {
        if (api.Side == EnumAppSide.Client)
        {
            MainAPI.Capi.Input.RegisterHotKey("modelcreator", "Model Creator", Vintagestory.API.Client.GlKeys.F9, Vintagestory.API.Client.HotkeyType.HelpAndOverlays);
            MainAPI.Capi.Input.SetHotKeyHandler("modelcreator", e =>
            {
                controller ??= new ModelCreatorController();

                if (guiModelCreator == null)
                {
                    guiModelCreator = new GuiModelCreator(controller);
                    guiModelCreator.TryOpen();
                }
                else
                {
                    if (guiModelCreator.IsOpened() == false)
                    {
                        guiModelCreator.TryOpen();
                    }
                    else
                    {
                        guiModelCreator.TryClose();
                        guiModelCreator = null;
                    }
                }

                return true;
            });

            //NuttyShaderRegistry.AddShader("vsmcthree:gridshader", "vsmcthree:gridshader", "vsmcgrid");
            //NuttyShaderRegistry.AddShader("vsmcthree:cubeshader", "vsmcthree:cubeshader", "vsmccube");
        }
    }
}