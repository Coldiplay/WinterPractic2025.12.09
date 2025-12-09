namespace WinterPractic2025._12._09.Model.Classes
{
    public class Student : Person
    {
        public uint StudTicketNumber { get; set; }
        public uint OrderEnrollmentNumber { get; set; }
        public DateOnly OrderEnrollmentDate { get; set; }

        public virtual Group Group {  get; set; }
    }
}
