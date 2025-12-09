namespace WinterPractic2025._12._09.Model.Classes
{
    public class Group
    {
        public ushort Id { get; set; }
        public DateOnly CreatedDate { get; set; }
        public string FormOfEducation { get; set; } = "Очная";
        public byte Course { get; set; }

        public virtual List<Person> Students { get; set; } = [];
    }
}
