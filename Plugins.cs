
using BepInEx;

namespace JesterTroll;

[BepInPlugin(
    "com.jestertroll.mod",
    "Jester Troll",
    "1.0.0"
)]
public class Plugin : BaseUnityPlugin
{
    private void Awake()
    {
        Logger.LogInfo("Jester Troll carregado!");
    }
}
