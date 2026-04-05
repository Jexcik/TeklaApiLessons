using System.Windows;
using TSM = Tekla.Structures.Model;
using TSG = Tekla.Structures.Geometry3d;
using TSMUI = Tekla.Structures.Model.UI;
using System.Collections;
using System;

namespace GirderSystemProject
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public string Step { get; set; } = "1000";
        public string GirderWidth { get; set; } = "3000";
        public string Material { get; set; } = "C245";
        public string PrimaryProfile { get; set; } = "I50B1_20_93";
        public string SecondaryProfile { get; set; } = "I20B1_20_93";
        public string ConnectionNumber { get; set; } = "185";

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void btn_CreateGirder_Click(object sender, RoutedEventArgs e)
        {
            TSM.Model model = new();
            if (model.GetConnectionStatus())
            {
                TSMUI.Picker picker = new();
                ArrayList array = picker.PickPoints(TSMUI.Picker.PickPointEnum.PICK_TWO_POINTS);
                GirderParameters girderParameters =new(Convert.ToDouble(GirderWidth),
                    Convert.ToDouble(Step),PrimaryProfile,SecondaryProfile,Material,array,
                    Convert.ToInt32(ConnectionNumber));

                TSM.TransformationPlane originTP=model.GetWorkPlaneHandler().GetCurrentTransformationPlane();
                GirderSystem girderSystem=new(girderParameters);
                model.GetWorkPlaneHandler().SetCurrentTransformationPlane(girderSystem.TransformationPlane);
                girderSystem.Insert();
                model.GetWorkPlaneHandler().SetCurrentTransformationPlane(originTP);
                model.CommitChanges();
            }
        }
    }
}
