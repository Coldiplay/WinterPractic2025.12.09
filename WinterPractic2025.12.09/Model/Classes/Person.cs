namespace WinterPractic2025._12._09.Model.Classes
{
    public class Person
    {
        public uint Id { get; set; }
        public string Name { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? Patronymic { get; set; } = null;
        public DateOnly Birthday { get; set; }
        public DateTime Created {  get; set; }
        public DateOnly? DateOfInvalid { get; set; } = null;

    }
}
