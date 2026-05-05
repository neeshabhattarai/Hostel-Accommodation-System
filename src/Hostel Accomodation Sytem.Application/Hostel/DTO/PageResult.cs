namespace Hostel_Accomodation_Sytem.Application.Hostel.DTO;

public class PageResult<T>
{
    private readonly List<T> _data;
    private readonly int _total;
    private readonly int _pageSize;
    private readonly int _pageNumber;
    public PageResult(List<T> data, int total, int pageSize, int pageNumber)
    {
        _data = data;
        _total = total;
        _pageSize = pageSize;
        _pageNumber = pageNumber;
    }
}