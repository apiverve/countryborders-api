using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.CountryBorders
{
    /// <summary>
    /// Query options for the Country Borders API
    /// </summary>
    public class CountryBordersQueryOptions
    {
        /// <summary>
        /// The country: a two-letter ISO code (e.g., CA), a three-letter code (CAN), UK, or an English name (Canada)
        /// </summary>
        [JsonProperty("country")]
        public string Country { get; set; }
    }
}
