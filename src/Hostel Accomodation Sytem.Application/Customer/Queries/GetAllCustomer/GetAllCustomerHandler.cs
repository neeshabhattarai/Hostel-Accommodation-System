using AutoMapper;
using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Customer.DTO;
using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Customer.Queries.GetAllCustomer;

public class GetAllCustomerHandler(ICustomer customerRepo,IMapper mapper):IRequestHandler<GetAllCustomerCommand,PageResult<ReadCustomerDTO>>
{
    public async Task<PageResult<ReadCustomerDTO>> Handle(GetAllCustomerCommand request, CancellationToken cancellationToken)
    {
        var sortDirection = request.direction == null ? SortDirection.Asc.ToLower() :
            request.direction == SortDirection.Desc.ToLower() ? SortDirection.Desc.ToLower() :
            SortDirection.Asc.ToLower();
        var (list,count)= await customerRepo.GetAllCustomer(request.pageIndex, request.pageSize, request.search, request.sortBy, sortDirection);
        var mapperList=mapper.Map<List<ReadCustomerDTO>>(list);
        return new PageResult<ReadCustomerDTO>(mapperList,count,request.pageSize, request.pageIndex,request.sortBy,sortDirection);
    }
}