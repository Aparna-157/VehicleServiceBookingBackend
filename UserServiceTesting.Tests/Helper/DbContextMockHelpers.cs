using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserService.Data;

namespace UserServiceTesting.Tests.Helper
{
    public class DbContextMockHelpers
    {
       
            public static UserDbContext GetInMemoryDbContext()
            {
                var options = new DbContextOptionsBuilder<UserDbContext>()
                    .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                    .Options;

                return new UserDbContext(options);
            }
        
    

}
}
