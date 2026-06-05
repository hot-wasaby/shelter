using System.Windows.Controls;
using AnimalShelter.ViewModels;

namespace AnimalShelter.Views
{
    public partial class AnimalsView : UserControl
    {
        public AnimalsView()
        {
            InitializeComponent();
            DataContext = new AnimalsViewModel();
        }
    }
}
