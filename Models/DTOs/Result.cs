using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Collections.Generic;

namespace OddsParser.Models.DTOs
{
    public class Result
    {
        public List<EventDto> Events { get; set; }
        public double TotalOdds { get; set; }
    }
}