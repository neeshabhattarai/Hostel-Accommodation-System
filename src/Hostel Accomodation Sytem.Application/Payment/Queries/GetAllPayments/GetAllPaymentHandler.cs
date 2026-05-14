using AutoMapper;
using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using Hostel_Accomodation_Sytem.Application.Payment.DTO;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Payment.Queries.GetAllPayments;

public class GetAllPaymentHandler(IPayment paymentRepo,IMapper mapper):IRequestHandler<GetAllPaymentCommand,PageResult<ReadPaymentDTO>>
{
    public async Task<PageResult<ReadPaymentDTO>> Handle(GetAllPaymentCommand request, CancellationToken cancellationToken)
    {
        var direction=request.sortDirection==null?SortDirection.Asc.ToLower()
            :request.sortDirection==SortDirection.Desc.ToLower()?SortDirection.Desc.ToLower():SortDirection.Asc.ToLower();
        var (list,count)=await paymentRepo.GetAllPayments(request.search, request.pageIndex, request.pageSize, request.orderBy, direction);
        var result=mapper.Map<List<ReadPaymentDTO>>(list);
        return new PageResult<ReadPaymentDTO>(result, count, request.pageSize, request.pageIndex, request.orderBy,
            direction);
    }
    
}