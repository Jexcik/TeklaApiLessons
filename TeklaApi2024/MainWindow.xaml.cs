using System;
using System.Collections;
using System.Windows;
using TSG = Tekla.Structures.Geometry3d;
using TSM = Tekla.Structures.Model;
using TSMUI = Tekla.Structures.Model.UI;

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

        private void btn_MoveWorkPlane_Click(object sender, RoutedEventArgs e)
        {
            ExecuteTeklaOperation(() =>
            {
                TSMUI.Picker picker = new();
                var obj = picker.PickObject(TSMUI.Picker.PickObjectEnum.PICK_ONE_OBJECT);
                if (obj is TSM.Beam beam)
                {
                    TSG.CoordinateSystem objCoordinateSystem = beam.GetCoordinateSystem();
                    TSM.TransformationPlane transformationPlane = new(objCoordinateSystem);
                    _model.GetWorkPlaneHandler().SetCurrentTransformationPlane(transformationPlane);
                }
                if (obj is TSM.Detail det)
                {
                    Hashtable ht = new();
                    det.GetAllUserProperties(ref ht);

                }
            });
        }

        private void btn_CreateDetail_Click(object sender, RoutedEventArgs e)
        {
            ExecuteTeklaOperation(() =>
            {
                TSMUI.Picker picker = new();
                var obj = picker.PickObject(TSMUI.Picker.PickObjectEnum.PICK_ONE_OBJECT);
                if (obj is TSM.Beam beam)
                {
                    Detail detail = new(beam as TSM.Part, 1002);
                    detail.Insert();
                }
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
