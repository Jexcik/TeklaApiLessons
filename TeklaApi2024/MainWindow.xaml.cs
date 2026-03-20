using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Tekla.Structures.Model;
using TSM = Tekla.Structures.Model;

namespace TeklaApi2024
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private TSM.Model _model;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btn_CreateBeam_Click(object sender, RoutedEventArgs e)
        {
            _model = _model ?? new TSM.Model();
            if (_model.GetConnectionStatus())
            {
                Beam beam = new();
                try
                {
                    beam.Insert();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                _model.CommitChanges();
            }
            else
            {
                MessageBox.Show("Не удалось подключиться к Tekla!");
            }
        }
    }
}
