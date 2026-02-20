using CQRS_lib.CQRS.Queries;
using CQRS_lib.Models;
using CQRS_lib.Repos.Base;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CQRS_lib.CQRS.Handlers
{
    public class GetIemByIdHandler : IRequestHandler<GetItemByIdQuery, Item>
    {
        public  IUnitWork _unitOfWork;

        public GetIemByIdHandler(IUnitWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        async Task<Item> IRequestHandler<GetItemByIdQuery, Item>.Handle(GetItemByIdQuery request, CancellationToken cancellationToken)
        {
            var item = await _unitOfWork.Items.GetBYIdAsync(request.id);

            return item;

        }
    }
}
