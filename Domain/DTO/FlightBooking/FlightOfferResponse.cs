using Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.FlightBooking
{
    public class FlightOfferResponse
    {
        public string Type { get; set; }
        public List<FlightOffer> FlightOffers { get; set; }
    }
}
