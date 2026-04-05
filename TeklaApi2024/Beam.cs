using TSG = Tekla.Structures.Geometry3d;
using TSM = Tekla.Structures.Model;

namespace TeklaApi2024
{
    public class Beam
    {
        private TSM.Beam _beam;

        /// <summary>
        /// Конструктор без параметров
        /// </summary>
        public Beam() : this(TSM.Beam.BeamTypeEnum.BEAM)
        {

        }

        /// <summary>
        /// Конструктор определяющий тип
        /// </summary>
        /// <param name="beamTypeEnum"></param>
        public Beam(TSM.Beam.BeamTypeEnum beamTypeEnum)
        {
            _beam = beamTypeEnum switch
            {
                TSM.Beam.BeamTypeEnum.BEAM => new TSM.Beam(TSM.Beam.BeamTypeEnum.BEAM),
                TSM.Beam.BeamTypeEnum.COLUMN => new TSM.Beam(TSM.Beam.BeamTypeEnum.COLUMN),
                TSM.Beam.BeamTypeEnum.PAD_FOOTING => new TSM.Beam(TSM.Beam.BeamTypeEnum.PAD_FOOTING),
                TSM.Beam.BeamTypeEnum.PANEL => new TSM.Beam(TSM.Beam.BeamTypeEnum.PANEL),
                TSM.Beam.BeamTypeEnum.STRIP_FOOTING => new TSM.Beam(TSM.Beam.BeamTypeEnum.STRIP_FOOTING),
                _ => new TSM.Beam()
            };
            SetDefaultValue();
        }

        public Beam(TSG.Point sp, TSG.Point ep)
        {
            _beam = new(sp, ep);
            SetDefaultValue();
        }

        public Beam(TSG.Point sp, TSG.Point ep, IParameters parameters)
        {
            _beam = new(sp, ep);
            SetDefaultValue();
            SetParameters(parameters);
        }

        private void SetParameters(IParameters parameters)
        {
            _beam.Name = parameters.Name;
            _beam.Material.MaterialString = parameters.Material;
            _beam.Profile.ProfileString = parameters.Profile;
            _beam.Class = parameters.Color;
            DepthEnum = TSM.Position.DepthEnum.BEHIND;
        }

        /// <summary>
        /// Имя балки
        /// </summary>
        public string Name
        {
            get => _beam.Name;
            set => _beam.Name = value;
        }

        /// <summary>
        /// Класс балки
        /// </summary>
        public string Color
        {
            get => _beam.Class;
            set => _beam.Class = value;
        }

        /// <summary>
        /// Номер профиля
        /// </summary>
        public string Profile
        {
            get => _beam.Profile.ProfileString;
            set => _beam.Profile.ProfileString = value;
        }

        /// <summary>
        /// Материал балки
        /// </summary>
        public string Material
        {
            get => _beam.Material.MaterialString;
            set => _beam.Material.MaterialString = value;
        }

        /// <summary>
        /// Строковое представление префикса сборки
        /// </summary>
        public string AssemblyPrefix
        {
            get => _beam.AssemblyNumber.Prefix;
            set => _beam.AssemblyNumber.Prefix = value;
        }

        /// <summary>
        /// Стартовый номер сборки
        /// </summary>
        public int AssemblyStartNumber
        {
            get => _beam.AssemblyNumber.StartNumber;
            set => _beam.AssemblyNumber.StartNumber = value;
        }

        /// <summary>
        /// Префикс детали
        /// </summary>
        public string PartPrefix
        {
            get => _beam.PartNumber.Prefix;
            set => _beam.PartNumber.Prefix = value;
        }

        /// <summary>
        /// Начальный номер детали
        /// </summary>
        public int PartStartNumber
        {
            get => _beam.PartNumber.StartNumber;
            set => _beam.PartNumber.StartNumber = value;
        }

        /// <summary>
        /// Начальная точка
        /// </summary>
        public TSG.Point StartPoint
        {
            get => _beam.StartPoint;
            set => _beam.StartPoint = value;
        }

        /// <summary>
        /// Конечная точка
        /// </summary>
        public TSG.Point EndPoint
        {
            get => _beam.EndPoint;
            set => _beam.EndPoint = value;
        }

        /// <summary>
        /// Позиция по глубине
        /// </summary>
        public TSM.Position.DepthEnum DepthEnum
        {
            get => _beam.Position.Depth;
            set => _beam.Position.Depth = value;
        }

        /// <summary>
        /// Отступ по глубине
        /// </summary>
        public double DepthOffset
        {
            get => _beam.Position.DepthOffset;
            set => _beam.Position.DepthOffset = value;
        }

        /// <summary>
        /// Позиция в плоскости план
        /// </summary>
        public TSM.Position.PlaneEnum PlaneEnum
        {
            get => _beam.Position.Plane;
            set => _beam.Position.Plane = value;
        }

        /// <summary>
        /// Отступ в плоскости план
        /// </summary>
        public double PlaneOffset
        {
            get => _beam.Position.PlaneOffset;
            set => _beam.Position.PlaneOffset = value;
        }

        /// <summary>
        /// Поворот
        /// </summary>
        public TSM.Position.RotationEnum RotationEnum
        {
            get => _beam.Position.Rotation;
            set => _beam.Position.Rotation = value;
        }

        /// <summary>
        /// Отступ для поворота
        /// </summary>
        public double RotationOffset
        {
            get => _beam.Position.RotationOffset;
            set => _beam.Position.RotationOffset = value;
        }

        public void Insert() => _beam.Insert();

        public TSM.Beam GetBeam() => _beam;

        private void SetDefaultValue(TSG.Point startPoint, TSG.Point endPoint)
        {
            Name = "Beam";
            AssemblyPrefix = "B";
            AssemblyStartNumber = 1;
            PartPrefix = "DET";
            PartStartNumber = 1;
            Profile = "I30B2_20_93";
            Material = "C245";
            StartPoint = startPoint;
            EndPoint = endPoint;
            DepthEnum = TSM.Position.DepthEnum.BEHIND;
            DepthOffset = 0;
            PlaneEnum = TSM.Position.PlaneEnum.MIDDLE;
            PlaneOffset = 0;
            RotationEnum = TSM.Position.RotationEnum.TOP;
            PlaneOffset = 0;
        }

        private void SetDefaultValue() => SetDefaultValue(new TSG.Point(0, 0, 0), new TSG.Point(6000, 0, 0));
    }
}
