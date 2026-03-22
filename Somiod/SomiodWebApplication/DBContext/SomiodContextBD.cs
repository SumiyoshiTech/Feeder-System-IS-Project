using SomiodWebApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;


namespace SomiodWebApplication.DBContext
{
    public class SomiodContextBD : DbContext
    {
            public SomiodContextBD()
                : base("name=Somiod_DB")
            {
                Database.SetInitializer<SomiodContextBD>(null);
            }

            public DbSet<Application> Applications { get; set; }
            public DbSet<Container> Containers { get; set; }
            public DbSet<ContentInstance> ContentInstances { get; set; }
            public DbSet<Subscription> Subscriptions { get; set; }

            protected override void OnModelCreating(DbModelBuilder modelBuilder)
            {
                // Application
                modelBuilder.Entity<Application>()
                    .ToTable("Applications")
                    .Property(a => a.ResourceName)
                    .HasColumnName("resource_name");

                // Container
                modelBuilder.Entity<Container>()
                    .ToTable("Containers")
                    .Property(c => c.ResourceName)
                    .HasColumnName("resource_name");

                modelBuilder.Entity<Container>()
                    .Property(c => c.ParentId)
                    .HasColumnName("parent_id");

                // ContentInstance
                modelBuilder.Entity<ContentInstance>()
                    .ToTable("ContentInstances")
                    .Property(ci => ci.ResourceName)
                    .HasColumnName("resource_name");

                modelBuilder.Entity<ContentInstance>()
                    .Property(ci => ci.ContentType)
                    .HasColumnName("content_type");

                modelBuilder.Entity<ContentInstance>()
                    .Property(ci => ci.ParentId)
                    .HasColumnName("parent_id");

                // Subscription
                modelBuilder.Entity<Subscription>()
                    .ToTable("Subscriptions")
                    .Property(s => s.ResourceName)
                    .HasColumnName("resource_name");

                modelBuilder.Entity<Subscription>()
                    .Property(s => s.ParentId)
                    .HasColumnName("parent_id");

                base.OnModelCreating(modelBuilder);
            }
        }
    }