namespace SmartKidsGuard.API.DTOs.RFID
{
    public class PairRFIDReadersToSchoolDto
    {
        public int SchoolId { get; set; }
        public int GateReadersCount { get; set; }
        public int BusReadersCount { get; set; }
    }
}
