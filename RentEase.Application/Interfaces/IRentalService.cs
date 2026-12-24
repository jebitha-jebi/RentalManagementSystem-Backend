using System;
using System.Collections.Generic;
using System.Text;
using RentEase.Application.DTOs;
namespace RentEase.Application.Interfaces
{
    public interface IRentalService
    {
        List<RentalDto> GetAllRentals();
        RentalDto GetRentalById(int id);
        int CreateRental(RentalDto rentalDto);
        RentalDto UpdateRental(RentalDto rentalDto);
        bool DeleteRental(int id);
    }
}
