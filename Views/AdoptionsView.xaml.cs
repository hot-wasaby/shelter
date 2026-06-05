using System.Windows.Controls;
using AnimalShelter.ViewModels;

namespace AnimalShelter.Views
{
    public partial class AdoptionsView : UserControl
    {
        public AdoptionsView()
        {
            InitializeComponent();
            DataContext = new AdoptionsViewModel();
        }
    }
}
