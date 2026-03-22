using System;
using System.Collections;
using TSG = Tekla.Structures.Geometry3d;
using TSM = Tekla.Structures.Model;

namespace TeklaApi2024
{
    public interface IParameters
    {
        TSM.Material Material { get; }
        TSM.Profile Profile { get; }
    }

    internal class ContourePlate
    {
        private TSM.ContourPlate plate;

        public ContourePlate() : this(new() { new TSM.ContourPoint(new TSG.Point(0, 0, 0), null), new TSM.ContourPoint(new TSG.Point(0, 500, 0), null), new TSM.ContourPoint(new TSG.Point(500, 500, 0), null), new TSM.ContourPoint(new TSG.Point(500, 0, 0), new TSM.Chamfer(0, 0, TSM.Chamfer.ChamferTypeEnum.CHAMFER_ARC_POINT)) }, null)
        {

        }

        public ContourePlate(ArrayList points, IParameters parameters)
        {
            plate = new TSM.ContourPlate();
            plate.Contour.ContourPoints = points;
            if (parameters is null) SetDefaultValue();
            else SetParameters();
        }

        /// <summary>
        /// Создать пластину
        /// </summary>
        public void Insert() => plate.Insert();

        /// <summary>
        /// Возвращает объект контурной пластины TeklaOpenAPI
        /// </summary>
        /// <returns>Объект контурной пластины TeklaOpenAPI</returns>
        public TSM.ContourPlate GetPlate()=>plate;

        // Имя пластины
        public string Name
        {
            get => plate.Name;
            set => plate.Name = value;
        }

        // Название профиля
        public string Profile
        {
            get => plate.Profile.ProfileString;
            set => plate.Profile.ProfileString = value;
        }

        // Материал балки
        public string Material
        {
            get => plate.Material.MaterialString;
            set => plate.Material.MaterialString = value;
        }

        // Префикс сборки
        public string AssemblyPrefix
        {
            get => plate.AssemblyNumber.Prefix;
            set => plate.AssemblyNumber.Prefix = value;
        }

        // Стартовый номер профиля
        public int AssemblyStartNumber
        {
            get => plate.AssemblyNumber.StartNumber;
            set => plate.AssemblyNumber.StartNumber = value;
        }

        public string PartPrefix
        {
            get => plate.PartNumber.Prefix;
            set => plate.PartNumber.Prefix = value;
        }

        public int PartStartNumber
        {
            get => plate.PartNumber.StartNumber;
            set => plate.PartNumber.StartNumber = value;
        }

        private void SetParameters()
        {
            return;
        }

        private void SetDefaultValue()
        {
            Name = "Plate";
            AssemblyPrefix = "NIPPL";
            AssemblyStartNumber = 1;
            PartPrefix = "NIPPL";
            PartStartNumber = 1;
            Material = "C245";
            Profile = "PL100";
        }

    }
}
