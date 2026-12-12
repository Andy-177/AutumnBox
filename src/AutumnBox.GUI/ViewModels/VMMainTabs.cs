using AutumnBox.GUI.Services;
using AutumnBox.Leafx.ObjectManagement;
using System.Collections.ObjectModel;

namespace AutumnBox.GUI.ViewModels
{
    class VMMainTabs : MVVM.ViewModelBase
    {
        [AutoInject]
        private readonly ITabsManager tabsManager;
        public ObservableCollection<ITabController> Tabs => tabsManager.Tabs;

        public VMMainTabs()
        {
            if (IsDesignMode()) return;
        }
    }
}
