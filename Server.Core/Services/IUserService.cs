using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Server.Core.Entities;

namespace Server.Core.Services
{
    public interface IUserService: IService<User>
    {
        string GeneratePasswordHash(string firstName, string password);

    }
}
