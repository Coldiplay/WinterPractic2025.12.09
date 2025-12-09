using WinterPractic2025._12._09.Model.Interfaces;

namespace WinterPractic2025._12._09.Model.Classes
{
    public class Movement(uint personId, ushort CabinetNumber, DateTime enter) : IMovement
    {
        public uint PersonId { get; set; } = personId;
        public ushort CabinetNumber { get; set; } = CabinetNumber;
        public DateTime EnterTime { get; set; } = enter;
        public DateTime? ExitTime { get; set; } = null;
    }
    
}