using PoharnyiWpf.Services;

namespace PoharnyiWpf.ViewModels;

public class AdminDashboardViewModel : BaseViewModel
{
    public ItalokViewModel      ItalokVM      { get; }
    public ErtekelesekViewModel ErtekelesekVM { get; }
    public RendelesekViewModel  RendelesekVM  { get; }
    public UserdataViewModel    UserdataVM    { get; }

    public AdminDashboardViewModel(IDialogService dialogs)
    {
        ItalokVM      = new ItalokViewModel(dialogs);
        ErtekelesekVM = new ErtekelesekViewModel(dialogs);
        RendelesekVM  = new RendelesekViewModel(dialogs);
        UserdataVM    = new UserdataViewModel(dialogs);
    }
}
