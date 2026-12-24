using System;
using System.Collections.Generic;
using System.Text;

namespace RentEase.Application.DTOs
{
    public class RentalDto
    {

        public int RentalID { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string PropertyName { get; set; } = string.Empty;

        public string PropertyAddress { get; set; } = string.Empty;

        public decimal RentAmount { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string PaymentStatus { get; set; } = string.Empty;
    }
}

