using TSG = Tekla.Structures.Geometry3d;
using TSM = Tekla.Structures.Model;

namespace TeklaApi2024
{
    internal class ContourePlate
    {
        private TSM.ContourPlate plate;
        public string Name
        {
            get => plate.Name;
            set => plate.Name = value;
        }

        public string Profile
        {
            get => plate.Profile.ProfileString;
            set => plate.Profile.ProfileString = value;
        }

        //Материал балки
        public string Material
        {
            get => plate.Material.MaterialString;
            set => plate.Material.MaterialString = value;
        }

        public string AssemblyPrefix
        {
            get => plate.AssemblyNumber.Prefix;
            set => plate.AssemblyNumber.Prefix = value;
        }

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
    }
}
