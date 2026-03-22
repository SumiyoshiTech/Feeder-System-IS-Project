using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SomiodWebApplication.Helpers
{
    public class NameGenerator
    {
        public static string GenerateResourceName(string prefix)
        {
            return $"{prefix}_{Guid.NewGuid():N}".Substring(0, prefix.Length + 9);
        }
    }
}