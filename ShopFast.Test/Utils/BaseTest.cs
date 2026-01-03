using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ShopFast.Application;
using ShopFast.Application.Mappers;
using ShopFast.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Test.Utils
{
    public class BaseTest
    {
        protected ShopFastDbContext BuildContext(string nameDb)
        {
            var options = new DbContextOptionsBuilder<ShopFastDbContext>()
                .UseInMemoryDatabase(databaseName: nameDb)
                .Options;
            var dbContext = new ShopFastDbContext(options, null!);
            return dbContext;
        }

        protected IMapper ConfigureAutoMapper()
        {
            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());

            var mappingConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new MapperConfig()); 
                cfg.LicenseKey = config["LuckyPennyKey"]; 
            }, loggerFactory);

            return mappingConfig.CreateMapper();
        }
    }
}