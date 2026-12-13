using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Common.Caching
{
    public interface ICacheInvalidationService
    {
        public void InvalidateResource(string key);
    }
}
