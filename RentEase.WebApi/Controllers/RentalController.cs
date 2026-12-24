using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RentEase.Application.DTOs;
using RentEase.Application.Interfaces;

namespace RentEase.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RentalController : ControllerBase
    {
        private readonly IRentalService rentalService;

        public RentalController(IRentalService rentalService)
        {
            this.rentalService = rentalService; 
        }

        [HttpGet("{id}")]
        public IActionResult GetRentalById(int id)
        {
            var rental = rentalService.GetRentalById(id);
            if (rental == null)
            {
                return NotFound();
            }
            return Ok(rental);
        }
        [HttpGet]
        public IActionResult GetAllRentals()
        {
            var rentals = rentalService.GetAllRentals();
            return Ok(rentals);
        }

        [HttpPost]
        public IActionResult CreateRental([FromBody] RentalDto rentalDto)
        {
            var id = rentalService.CreateRental(rentalDto);
            return CreatedAtAction(nameof(GetRentalById), new { id }, rentalDto);
        }
        [HttpPut("{id}")]
        public IActionResult UpdateRental(int id, [FromBody] RentalDto rentalDto)
        {
            var rental = rentalService.GetRentalById(id);
            if (rental == null)
            {
                return NotFound();
            }
            rentalDto.RentalID = id;
            var updatedRental = rentalService.UpdateRental(rentalDto);
            return Ok(updatedRental);
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteRental(int id)
        {
            var rental = rentalService.GetRentalById(id);
            if (rental == null)
            {
                return NotFound();
            }
            rentalService.DeleteRental(id);
            return NoContent();
        }   
    }
}
