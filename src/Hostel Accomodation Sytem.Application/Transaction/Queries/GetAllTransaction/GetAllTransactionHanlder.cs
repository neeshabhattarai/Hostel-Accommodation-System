using AutoMapper;
using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using Hostel_Accomodation_Sytem.Application.Transaction.DTO;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Transaction.Queries.GetAllTransaction;

public class GetAllTransactionHanlder(ITransaction transactionRepo,IMapper mapper):IRequestHandler<GetAllTransactionCommand,PageResult<ReadTransactionDTO>>
{
    public async Task<PageResult<ReadTransactionDTO>> Handle(GetAllTransactionCommand request, CancellationToken cancellationToken)
    {
        var sortDirection = request.direction == null ? SortDirection.Asc.ToLower() :
            request.direction == SortDirection.Desc.ToLower() ? SortDirection.Desc.ToLower() :
            SortDirection.Asc.ToLower();
      var (list,count)=  transactionRepo.GetAllTransaction(request.search, request.pageIndex, request.pageSize, request.sortBy,
            sortDirection);
      var mapperList = mapper.Map<List<ReadTransactionDTO>>(list);
        return new PageResult<ReadTransactionDTO>(mapperList,count, request.pageSize, request.pageIndex,request.sortBy, sortDirection);
    }
}