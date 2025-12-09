namespace WinterPractic2025._12._09.Model.Interfaces
{
    public interface IMovement
    {
        uint PersonId { get; set; }
        ushort CabinetNumber { get; set; }
        public DateTime EnterTime { get; set; }
        public DateTime? ExitTime { get; set; }
    }
}
