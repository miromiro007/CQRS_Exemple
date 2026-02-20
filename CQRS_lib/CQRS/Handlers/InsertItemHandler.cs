using CQRS_lib.CQRS.Commands;
using CQRS_lib.Models;
using CQRS_lib.Repos.Base;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CQRS_lib.CQRS.Handlers
{
    public class InsertItemHandler : IRequestHandler<InsertItemCommand, Item>
    {
        IUnitWork _unitWork;

        public InsertItemHandler(IUnitWork unitWork)
        {
            _unitWork = unitWork;
        }
        public async Task<Item> Handle(InsertItemCommand request, CancellationToken cancellationToken)
        {
            await _unitWork.Items.AddAsync(request.item);
            await _unitWork.CommitChangeAsync();
            return request.item;
        }
    }
}
