
namespace JesterTroll.Roles;

public class Jester
{
    public const string RoleName = "Jester";

    public static bool IsEnabled { get; set; } = true;

    public static void Initialize()
    {
        IsEnabled = true;
    }
}
