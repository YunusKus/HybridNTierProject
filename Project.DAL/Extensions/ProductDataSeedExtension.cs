using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bogus.DataSets;
using Microsoft.EntityFrameworkCore;
using Project.ENTITIES.Models;

namespace Project.DAL.Extensions
{
    public static class ProductDataSeedExtension
    {
        public static void SeedProducts(ModelBuilder modelBuilder)
        {
            List<Product> products = new();

            for (int i = 1; i < 10; i++) 
            {
                Product p = new()
                {
                    ID = i,
                    ProductName = new Commerce("en").ProductName(),
                    UnitPrice = Convert.ToDecimal(new Commerce("en").Price()),
                    UnitsInStock = 100,
                    CategoryID = i,
                    ImagePath = new Images().Nightlife()
                };
                products.Add(p);    
            }

            modelBuilder.Entity<Product>().HasData(products);
        }
    }
}
