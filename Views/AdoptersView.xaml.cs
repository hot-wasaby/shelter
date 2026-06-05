using System.Windows.Controls;
using AnimalShelter.ViewModels;

namespace AnimalShelter.Views
{
    public partial class AdoptersView : UserControl
    {
        public AdoptersView()
        {
            InitializeComponent();
            DataContext = new AdoptersViewModel();
        }
    }
}
