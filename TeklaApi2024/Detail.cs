namespace TeklaApi2024;

using TSG = Tekla.Structures.Geometry3d;
using TSM = Tekla.Structures.Model;

internal class Detail
{
    private TSM.Detail detail;

    public Detail(TSM.Part part, int numberComponent)
    {
        detail = new TSM.Detail();
        detail.Name = "End Plate";
        detail.Number = numberComponent;
        detail.UpVector = new TSG.Vector();
        detail.DetailType = Tekla.Structures.DetailTypeEnum.END;
        detail.AutoDirectionType = Tekla.Structures.AutoDirectionTypeEnum.AUTODIR_DETAIL;
        detail.PositionType = Tekla.Structures.PositionTypeEnum.MIDDLE_PLANE;
        detail.SetPrimaryObject(part);
        detail.SetReferencePoint(new TSG.Point(500, 0, 0));
        detail.SetAttribute("hpl1", 950);
        detail.SetAttribute("bpl1", 900);
        detail.LoadAttributesFromFile("standard");
    }

    public void Insert() => detail.Insert();
}
