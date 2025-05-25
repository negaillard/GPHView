using DatabaseImplement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseImplement
{
	public class GPHDatabase : DbContext
	{
		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			if (optionsBuilder.IsConfigured == false)
			{
				optionsBuilder.UseSqlServer(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=GPHDatabase;Integrated Security=True;MultipleActiveResultSets=True;;TrustServerCertificate=True")
				.LogTo(Console.WriteLine, LogLevel.Information) // <-- вот это логирует SQL!
				.EnableSensitiveDataLogging()// покажет значения параметров
				;
				
			}
			base.OnConfiguring(optionsBuilder);
		}
		//public virtual DbSet<Admin> Admins { set; get; }
		public virtual DbSet<Akt> Akts { set; get; }
		public virtual DbSet<Buh> Buhs { set; get; }
		public virtual DbSet<Fac> Facs { set; get; }
		public virtual DbSet<Gph> Gphs { set; get; }
		public virtual DbSet<Group> Groups { set; get; }
		public virtual DbSet<Kaf> Kafs { set; get; }
		public virtual DbSet<Month> Months { set; get; }
		public virtual DbSet<Nap> Naps { set; get; }
		public virtual DbSet<Subject> Subjects { set; get; }
		public virtual DbSet<Worker> Workers { set; get; }
		public virtual DbSet<GphGroup> GphGroups { set; get; }
	}
}
