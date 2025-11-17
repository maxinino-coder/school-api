using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using School.Fields;

namespace School.Models
{
	public class SchoolContext: DbContext
	{
		public SchoolContext(DbContextOptions<SchoolContext> options) : base(options)
		{
		}

        public DbSet<schools> schools { get; set;}
        public DbSet<classes> classes { get; set; }
        public DbSet<students> students { get; set; }
        public DbSet<subjects> subjects { get; set; }
        public DbSet<staff> staff { get; set; }
        public DbSet<subjectclass> subjectclass { get; set; }
        public DbSet<studentguardians> studentguardians { get; set; }
       // public DbSet<schoolsubjects> schoolsubjects { get; set; }
        public DbSet<subjectschool> subjectschool { get; set; }
        //public DbSet<subjectstudent> subjectstudent { get; set; }
        public DbSet<subject_teacher> subject_teacher { get; set; }
        public DbSet<gender> gender { get; set; }
        public DbSet<guardians> guardians { get; set; }
       // public DbSet<schoolguardian> schoolguardian { get; set; }
        public DbSet<studentclass> studentclass { get; set; }
        public DbSet<position> position { get; set; }
        public DbSet<qualification> qualification { get; set; }
        public DbSet<fieldof_work> fieldof_work { get; set; }
        public DbSet<school_type> school_type { get; set; }
        public DbSet<fees> fees { get; set; }
        public DbSet<studentpayment> studentpayment { get; set;}
       // public DbSet<grade> grade { get; set;}
        public DbSet<status> status { get; set; }
    }
   
}

