namespace WinterPractic2025._12._09.Model.Interfaces
{
    public interface ILection
    {
        byte LectionStartOrder { get; set; }
        byte Duration { get; set; }
        ushort GroupNumber { get; set; }
        uint LecturerId { get; set; }
        string SubjectTitle { get; set; }
        ushort CabinetNumber { get; set; }
    }
}
