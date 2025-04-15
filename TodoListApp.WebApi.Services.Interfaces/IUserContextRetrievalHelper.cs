using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListApp.WebApi.Services.Interfaces
{
    public interface IUserContextRetrievalHelper
    {
        public long Id { get; }

        public bool IsAuthenticated { get; }

        public bool IsAdmin { get; }
    }
}
