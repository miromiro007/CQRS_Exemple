using CQRS_lib.CQRS.Commands;
using CQRS_lib.Models;
using CQRS_lib.Repos.Base;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CQRS_lib.CQRS.Handlers
{
    public class DeleteItemHandler : IRequestHandler<DeleteItemCommand, String>
    {
        private readonly IUnitWork _unitWork;

        public DeleteItemHandler(IUnitWork unitWork)
        {
            _unitWork = unitWork;
        }
        public async Task<String> Handle(DeleteItemCommand request, CancellationToken cancellationToken)
        {
            await  _unitWork.Items.DeleteAsync(request.id);
            await _unitWork.CommitChangeAsync();

            return "Deleted Item with id: " + request.id;
        }
    }
}
