namespace Hostel_Accomodation_Sytem.Application.Hostel.DTO;

public class PageResult<T>
{
    public List<T> _data{get;set;}
    public  int _total{get;set;}
    public int From{get;set;}
    public int To{get;set;}
    public PageResult(List<T> data, int total, int pageSize, int pageNumber)
    {
        _data = data;
        _total = total;
        From=(pageNumber-1)*pageSize+1;
        To=From+pageSize-1;
    }
}