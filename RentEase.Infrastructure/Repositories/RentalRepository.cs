using RentEase.Domain.Entities;
using RentEase.Domain.Interfaces;

using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using RentEase.WebApi.Data;

namespace RentEase.Infrastructure.Repositories
{
    public class RentalRepository : IRentalRepository
    {
        private readonly AppDbContext dbContext;

        public RentalRepository(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public int CreateRental(Rental rental)
        {
          dbContext.Rentals.Add(rental);
            dbContext.SaveChanges();
            return rental.RentalID; 
        }

        public bool DeleteRental(int id)
        {
            var rental = GetRentalById(id);
            if (rental == null)
            {
                return false;
            }
            dbContext.Rentals.Remove(rental);
            dbContext.SaveChanges();
            return true;
        }

        public List<Rental> GetAllRentals()
        {
            return dbContext.Rentals.ToList();
        }

        public Rental GetRentalById(int id)
        {
            return dbContext.Rentals.FirstOrDefault(r => r.RentalID == id);
        }

      public Rental UpdateRental(Rental rental)
        {
            dbContext.Rentals.Update(rental);
            dbContext.SaveChanges();
            return rental;
        }
    
    }
}
