using System.Collections;
using TSG = Tekla.Structures.Geometry3d;
using TSM = Tekla.Structures.Model;

namespace TeklaApi2024
{
    internal class AssemblyColumn
    {
        Beam mainPart;
        ContourePlate secondaryPart;
        TSM.Assembly assembly;

        public AssemblyColumn()
        {
            mainPart = new Beam(new TSG.Point(0, 0, 0), new TSG.Point(0, 0, 6000));
            secondaryPart = new ContourePlate(CalculatePlatePoints(),null);
        }

        public void Isert()
        {
            mainPart.Insert();
            secondaryPart.Insert();
            assembly=mainPart.GetBeam().GetAssembly();
            assembly.Add(secondaryPart.GetPlate());
            assembly.Modify();
        }

        private ArrayList CalculatePlatePoints()
        {
            ArrayList arrayList = new ();
            TSG.Point bP=mainPart.StartPoint;
            TSM.ContourPoint p1 = new TSM.ContourPoint(new TSG.Point(bP.X - 250, bP.Y - 250, bP.Z), null);
            TSM.ContourPoint p2 = new TSM.ContourPoint(new TSG.Point(bP.X - 250, bP.Y + 250, bP.Z), null);
            TSM.ContourPoint p3 = new TSM.ContourPoint(new TSG.Point(bP.X + 250, bP.Y + 250, bP.Z), null);
            TSM.ContourPoint p4 = new TSM.ContourPoint(new TSG.Point(bP.X + 250, bP.Y - 250, bP.Z), null);
            arrayList.Add(p1);
            arrayList.Add(p2);
            arrayList.Add(p3);
            arrayList.Add(p4);
            return arrayList;
        }
    }
}
