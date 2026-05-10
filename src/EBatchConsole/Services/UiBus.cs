namespace EBatchConsole.Services;

/// <summary>
/// Mini event bus scoped al circuito Blazor: usato dalla TopBar
/// per chiedere al MainLayout di aprire il KPI Studio.
/// </summary>
public class UiBus
{
    public event Action? OpenKpiStudio;
    public void RequestKpiStudio() => OpenKpiStudio?.Invoke();
}
