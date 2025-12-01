using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.ComponentModel.DataAnnotations;


namespace GreenGo.Models
{
    public class PaymentDetailsSession
    {
        public string PlaceName { get; set; }
        public decimal TotalFee { get; set; }
        public string CartDataJson { get; set; }
    }
}