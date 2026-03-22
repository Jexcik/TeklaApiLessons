using System;
using System.Windows;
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
            ExecuteTeklaOperation(() =>
            {
                Beam beam = new();
                beam.Insert();
            });
        }

        private void btn_CreatePlate_Click(object sender, RoutedEventArgs e)
        {
            ExecuteTeklaOperation(() =>
            {
                ContourePlate plate = new();
                plate.Insert();
            });
        }

        private void btn_CreateAssembly_Click(object sender, RoutedEventArgs e)
        {
            ExecuteTeklaOperation(() =>
            {
                AssemblyColumn assemblyColumn = new();
                assemblyColumn.Isert();
            });
        }

        private void ExecuteTeklaOperation(Action operation)
        {
            _model = _model ?? new TSM.Model();
            if (_model.GetConnectionStatus())
            {
                try
                {
                    operation();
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
