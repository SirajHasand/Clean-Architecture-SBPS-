namespace Afmis.Common.Dtos
{
    public class ResponseDto
    {
        public string Id { get; set; }

        public ResponseDto(string id)
        {
            Id = id;
        }

        public ResponseDto() { }
    }
}