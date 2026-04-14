using System;
using System.Collections.Generic;
using System.Text;

namespace ProviderOptimizer.Domain.Entities
{
    public class Provider
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Location Location { get; set; }
        public double Rating { get; set; }
        public bool Availability { get; set; }
        public bool IsAvailable() => Availability;
    }
}
