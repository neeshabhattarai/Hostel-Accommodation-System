namespace Hostel_Accomodation_System.Constant;

public class CheckoutRequest
{
    public string BookingId { get; set; } = "";

    public string RoomId { get; set; } = "";

    public string RoomName { get; set; } = "";

    public decimal Amount { get; set; }

    public string Currency { get; set; } = "usd";

    public int Nights { get; set; }

    public int Guests { get; set; }

    public string CheckIn { get; set; } = "";

    public string CheckOut { get; set; } = "";

    public string CustomerEmail { get; set; } = "";

    public string SuccessUrl { get; set; } = "";

    public string CancelUrl { get; set; } = "";
}