namespace IFSCServices.DTOs
{
    public class IFSCResponseDto
    {
        public string MICR { get; set; } = string.Empty;

        public string SWIFT { get; set; } = string.Empty;

        public string CONTACT { get; set; } = string.Empty;

        public string CITY { get; set; } = string.Empty;

        public string ADDRESS { get; set; } = string.Empty;

        public string STATE { get; set; } = string.Empty;

        public string DISTRICT { get; set; } = string.Empty;

        public bool UPI { get; set; }

        public string BRANCH { get; set; } = string.Empty;

        public string ISO3166 { get; set; } = string.Empty;

        public string CENTRE { get; set; } = string.Empty;

        public bool IMPS { get; set; }

        public bool NEFT { get; set; }

        public bool RTGS { get; set; }

        public string BANK { get; set; } = string.Empty;

        public string BANKCODE { get; set; } = string.Empty;

        public string IFSC { get; set; } = string.Empty;
    }
}
