using ETF_FLO.ViewModels;

namespace ETF_FLO.Views
{
    public sealed partial class ETF_FLOView
    {
        public ETF_FLOView(ETF_FLOViewModel viewModel)
        {
            DataContext = viewModel;
            InitializeComponent();
        }
    }
}