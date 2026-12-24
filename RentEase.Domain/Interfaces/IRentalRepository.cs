using RentEase.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RentEase.Domain.Interfaces
{
    public interface IRentalRepository
    {
        List<Rental> GetAllRentals();
        Rental GetRentalById(int id);
        int CreateRental(Rental rental);
        Rental UpdateRental(Rental rental);
        bool DeleteRental(int id);

    }
}
