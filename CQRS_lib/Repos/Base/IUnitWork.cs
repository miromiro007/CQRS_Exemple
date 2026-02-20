using CQRS_lib.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CQRS_lib.Repos.Base
{
    public interface IUnitWork : IDisposable
    {

        IRepository<Item> Items { get; }

        int CommitChange();
        Task<int> CommitChangeAsync();
    }
}
