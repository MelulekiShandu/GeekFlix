using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.Security.Policy;
using System.Diagnostics;

namespace GeekFlix.Models
{
	public class Subscriber
	{
		[Required]
		[Key]
        [MinLength(13),MaxLength(13)] 
        public string Subscriber_ID { get; set; }
		[Required]
		public string Subscriber_Name { get; set; }
		[Required]
		[EmailAddress]
		public string Subscriber_Email { get; set; }
		
		public int MonthsSubcribed { get; set; }
		public double SubscriptionFee { get; set; }

		//Foreign Key
		public Package Packages { get; set; }
		public virtual int Package_ID{get;set;}

		//Solution
		//first lets get the package name using the package id 
		public string GetPackage()
		{
			FlixDbContext db = new FlixDbContext();
			var Packname = (from p in db.Packages
							where p.Package_ID == Package_ID
							select p.Package_Name
				).Single();
			return Packname;
		}
		// now let us calculate the total fees due to us.
		public double calculateFee()
		{
			double sFee = 0;
			if (GetPackage()=="Standard")
			{
				sFee = 80 * MonthsSubcribed;
			}
			else if (GetPackage()=="Premium")
			{
				sFee = 150 * MonthsSubcribed;
			}
			return sFee;
		}



	}
}