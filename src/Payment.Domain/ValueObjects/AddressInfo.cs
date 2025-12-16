using System.Collections.Generic;
using Payment.Domain.Common;

namespace Payment.Domain.ValueObjects;

public record AddressInfo(
    string City, 
    string? District, 
    string Country, 
    string? PostalCode, 
    string AddressLine
);
