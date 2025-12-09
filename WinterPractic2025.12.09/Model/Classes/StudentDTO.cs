using WinterPractic2025._12._09.Model.Interfaces;

namespace WinterPractic2025._12._09.Model.Classes
{
    public class StudentDTO
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Patronymic { get; set; }
        public ushort GroupNumber {  get; set; }
        public IEnumerable<ILection> LecturesForWeek {  get; set; }
        public byte Course {  get; set; }
        public string FormOfEducation { get; set; }
    }
}
