using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Dtos.Donations
{
    public record DonationCreationRequest(decimal Amount, String Currency)
    {
    }
}
