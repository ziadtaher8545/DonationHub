using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Common.Caching
{
    public interface ICacheVersionService
    {

        long GetVersion(string resource);

        long IncrementVersion(string resource);
    }

}
