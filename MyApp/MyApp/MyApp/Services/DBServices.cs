using Microsoft.EntityFrameworkCore;
using MyApp.Models;
using MyApp.Dal;
using MyApp.Models;

namespace MyApp.Services
{
   

    
        public class DBServices
        {
            private readonly MyAppDbContext _dbContext;
            public DBServices()
            {
                var configuration = new ConfigurationBuilder()
                    .AddJsonFile("appsettings.json")
                    .Build();

                string conStr = configuration.GetConnectionString("SQLServerConnection");

                var contextOptions = new DbContextOptionsBuilder<MyAppDbContext>()
                .UseSqlServer(conStr)
                .Options;
                _dbContext = new MyAppDbContext(contextOptions);
            }
            public List<Slider> GetAllSliders()
            {
                return (from s in _dbContext.slider
                        orderby s.DisplayOrderNo
                        select s).ToList();
                // return  _dbContext.sliders.ToList();
            }
        }
    }

