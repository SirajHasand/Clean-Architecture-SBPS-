namespace Afmis.Common.Dtos
{
    public class LookupDto
    {
        public decimal value { get; set; }
        public string label { get; set; }
        public bool isSelected { get; set; }
    }

    public class LookupDto<TValue> : LookupDto
    {
        public new TValue value { get; set; }
    }
}