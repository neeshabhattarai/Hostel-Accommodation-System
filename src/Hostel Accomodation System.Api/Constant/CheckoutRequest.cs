namespace Hostel_Accomodation_System.Constant;

public class CheckoutRequest
{
        public string BookingId  { get; set; } = "";
        public string RoomId     { get; set; } = "";
        public string RoomName   { get; set; } = "";
        public decimal Amount    { get; set; }
        public string Currency   { get; set; } = "usd";
        public string SuccessUrl { get; set; } = "";
        public string CancelUrl { get; set; } = "";
}