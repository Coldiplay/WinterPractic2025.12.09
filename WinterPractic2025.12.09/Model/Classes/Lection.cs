using WinterPractic2025._12._09.Model.Interfaces;

namespace WinterPractic2025._12._09.Model.Classes
{

    public class Lection : ILection
    {
        public byte LectionStartOrder { get; set; }
        public byte Duration { get; set; }
        public ushort GroupNumber { get; set; }
        public uint LecturerId { get; set; }
        public string SubjectTitle { get; set; }
        public ushort CabinetNumber { get; set; }

    }
}