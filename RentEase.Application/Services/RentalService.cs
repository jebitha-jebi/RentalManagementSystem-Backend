using AutoMapper;
using RentEase.Application.DTOs;
using RentEase.Application.Interfaces;
using RentEase.Domain.Entities;
using RentEase.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace RentEase.Application.Services
{
    public class RentalService : IRentalService
    {
        private readonly IRentalRepository rentalRepository;
        private readonly IMapper mapper;

        public RentalService(IRentalRepository rentalRepository,IMapper mapper)
        {
            this.rentalRepository = rentalRepository;
            this.mapper = mapper;
        }
        public int CreateRental(RentalDto rentalDto)
        {
            RentEase.Domain.Entities.Rental rental = mapper.Map<Rental>(rentalDto);
            return rentalRepository.CreateRental(rental);
        }

        public bool DeleteRental(int id)
        {
            var rental = rentalRepository.GetRentalById(id);
            rentalRepository.DeleteRental(id);
            return true;
        }

        public List<RentalDto> GetAllRentals()
        {
            var rentals = rentalRepository.GetAllRentals();
            return mapper.Map<List<RentalDto>>(rentals);
        }

        public RentalDto GetRentalById(int id)
        {
            var rental = rentalRepository.GetRentalById(id);
            return mapper.Map<RentalDto>(rental);
        }   
        

        public RentalDto UpdateRental(RentalDto rentalDto)
        {
            var rental = mapper.Map<Rental>(rentalDto);
            var updatedRental = rentalRepository.UpdateRental(rental);
            return mapper.Map<RentalDto>(updatedRental);

        }
    }
}
