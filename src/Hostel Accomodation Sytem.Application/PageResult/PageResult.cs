namespace Hostel_Accomodation_Sytem.Application.Hostel.DTO;

public class PageResult<T>
{
    public string? _sortDirection{ get; set; }
    public List<T> _data{get;set;}
    public  int _total{get;set;}
    public int _from{get;set;}
    public int _to{get;set;}
    public string? _orderBy{get;set;}
    public PageResult(List<T> data, int total, int pageSize, int pageNumber,string? orderBy,string? sortDirection)
    {
        _sortDirection = sortDirection;
        _data = data;
        _total = total;
        _from=(pageNumber-1)*pageSize+1;
        _to=_from+pageSize-1;
        _orderBy=orderBy;
    }
}