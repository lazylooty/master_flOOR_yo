using master_floor.Views;

namespace master_floor
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("materialCalculatorPage", typeof(MaterialCalculatorPage));
            Routing.RegisterRoute("partnerEditPage", typeof(PartnerEditPage));
            Routing.RegisterRoute("partnerHistoryPage", typeof(PartnerHistoryPage));
        }
    }
}
