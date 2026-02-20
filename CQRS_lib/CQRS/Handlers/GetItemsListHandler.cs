using CQRS_lib.CQRS.Queries;
using CQRS_lib.Models;
using CQRS_lib.Repos.Base;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CQRS_lib.CQRS.Handlers
{
    public class GetItemsListHandler : IRequestHandler<GetAllItemsQuery, List<Item>>
    {
        public readonly IUnitWork _unitWork;

        public GetItemsListHandler(IUnitWork unitWork)
        {
            _unitWork = unitWork;
        }
        public async Task<List<Item>> Handle(GetAllItemsQuery request, CancellationToken cancellationToken)
        {
            var items = await _unitWork.Items.GetAllAsync();
            return items.ToList();
        } 
    }
}
 