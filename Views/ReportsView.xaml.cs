using System.Windows.Controls;
using AnimalShelter.ViewModels;

namespace AnimalShelter.Views
{
    public partial class ReportsView : UserControl
    {
        public ReportsView()
        {
            InitializeComponent();
            DataContext = new ReportsViewModel();
        }
    }
}
