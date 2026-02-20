using CQRS_lib.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CQRS_lib.CQRS.Commands
{
     public record class DeleteItemCommand(int id):IRequest<String>
    {
    }
}
