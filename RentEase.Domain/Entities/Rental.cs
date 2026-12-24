using System;
using System.Collections.Generic;
using System.Text;

namespace RentEase.Domain.Entities
{
    public class Rental
    {

        public int RentalId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string MobileNumber { get; set; } = string.Empty;

        public string PropertyName { get; set; } = string.Empty;

        public string PropertyAddress { get; set; } = string.Empty;

        public decimal RentAmount { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string PaymentStatus { get; set; } = string.Empty;
    }
}

