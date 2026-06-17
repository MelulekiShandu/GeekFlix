using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace GeekFlix.Models
{
	public class FlixDbContext:DbContext
	{
		public FlixDbContext() : base("FlxDb")
		{

		}
		public virtual DbSet<Package> Packages { get; set; }
		public virtual DbSet<Subscriber> Subscribers { get; set; }
	}
}