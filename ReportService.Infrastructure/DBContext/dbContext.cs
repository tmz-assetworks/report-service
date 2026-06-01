using AssetsService.Core.Entities;
using Microsoft.EntityFrameworkCore;
using ReportService.Core.Entities;
using ReportService.Core.Models;
using ReportService.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportService.Infrastructure.DBContext
{
    public partial class dbContext : DbContext
    {
        public dbContext()
        {
        }

        public dbContext(DbContextOptions<dbContext> options)
            : base(options)
        {
        }
        public virtual DbSet<ChargerStatus> ChargerStatuses { get; set; } = null!;
       
        public virtual DbSet<ChargingSession> ChargingSessions { get; set; } = null!;
       
        public virtual DbSet<OcppEventLog> OcppEventLogs { get; set; } = null!;
       
        public virtual DbSet<ReserveNowHistory> ReserveNowHistory { get; set; } = null!;

        public DbSet<SubscriptionTransationReport> SubscriptionTransationReport { get; set; }
        public DbSet<TransationReport> TransationReport { get; set; }
        public DbSet<Core.Entities.OperatorUserMapper> OperatorUserMapper { get; set; }
        
        public DbSet<PaymentTransaction> PaymentTransaction { get; set; }
        public DbSet<PriceType> PriceType { get; set; }
        public DbSet<SubscriptionPlan> SubscriptionPlan { get; set; }
        
        public DbSet<Core.Entities.Users> Users { get; set; }
        public DbSet<SubscriptionPlanType> SubscriptionPlanType { get; set; }
        public DbSet<Locations> Locations { get; set; }
        public DbSet<PricePlan> PricePlan { get; set; }
        public virtual DbSet<Charger> Charger { get; set; }
        public virtual DbSet<LocationAddress> LocationAddress { get; set; }

       // public virtual DbSet<OperatorUserMapper> OperatorUserMapper { get; set; }
   
        public virtual DbSet<LocationStatus> LocationStatus { get; set; }
     
       // public virtual DbSet<Users> Users { get; set; }
        public virtual DbSet<Port> Port { get; set; }
        public virtual DbSet<ChargerType> ChargerType { get; set; }
        public virtual DbSet<VehicleRFID> VehicleRFID { get; set; }
		public virtual DbSet<Vehicle> Vehicle { get; set; }
		public virtual DbSet<Department> Department { get; set; }
        public DbSet<ClientBillingConfiguration> ClientBillingConfiguration { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ChargingSession>(entity =>
            {
                entity.ToTable("ChargingSessions");

                entity.Property(e => e.Id).HasColumnName("Id");

                entity.Property(e => e.ChargerId).HasColumnName("ChargerId");

                entity.Property(e => e.ChargingCost).HasColumnName("ChargingCost");

                entity.Property(e => e.ChargingStatus)
                    .HasMaxLength(255)
                    .HasColumnName("ChargingStatus");

                entity.Property(e => e.ConnectorId).HasColumnName("ConnectorId");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasColumnName("CreatedOn");

                entity.Property(e => e.DeviceId)
                    .HasMaxLength(255)
                    .HasColumnName("DeviceId");

                entity.Property(e => e.EndMeterValue).HasColumnName("EndMeterValue");

                entity.Property(e => e.EndSoc).HasColumnName("EndSoc");

                entity.Property(e => e.EndTime)
                    .HasColumnType("datetime")
                    .HasColumnName("EndTime");

                entity.Property(e => e.ModifiedAt)
                    .HasColumnType("datetime")
                    .HasColumnName("ModifiedOn");

                entity.Property(e => e.ReasonForStop)
                    .HasMaxLength(255)
                    .HasColumnName("ReasonForStop");

                entity.Property(e => e.StartMeterValue).HasColumnName("StartMeterValue");

                entity.Property(e => e.StartSoc).HasColumnName("StartSoc");

                entity.Property(e => e.StartTime)
                    .HasColumnType("datetime")
                    .HasColumnName("StartTime");
            });

            modelBuilder.Entity<OcppEventLog>(entity =>
            {
                entity.ToTable("OcppEventLogs");

                entity.Property(e => e.Id)
                    .HasColumnName("Id");

                entity.Property(e => e.CreatedAt).HasColumnType("datetime").HasColumnName("CreatedOn");

                entity.Property(e => e.DeviceId).HasMaxLength(255).HasColumnName("DeviceId");
                entity.Property(e => e.EventLogDataSource).HasMaxLength(255).HasColumnName("EventLogDataSource");

                entity.Property(e => e.ModifiedAt).HasColumnType("datetime").HasColumnName("ModifiedOn");
                entity.Property(e => e.RequestId).HasMaxLength(255).HasColumnName("RequestId");
                entity.Property(e => e.RequestPayload).HasMaxLength(2600).HasColumnName("RequestPayload");
                entity.Property(e => e.RequestType).HasMaxLength(255).HasColumnName("RequestType");
                entity.Property(e => e.ResponsePayload).HasMaxLength(2600).HasColumnName("ResponsePayload");
                entity.Property(e => e.ErrorCode).HasColumnType("nvarchar(50)").HasColumnName("ErrorCode");


            });
            modelBuilder.Entity<ChargerStatus>(entity =>
            {
                entity.ToTable("ChargerStatus");

                entity.Property(e => e.Id)
                    .HasColumnName("Id");

                entity.Property(e => e.ChargerId)
                .HasColumnName("ChargerId");

                entity.Property(e => e.Chargerstatus)
                    .HasMaxLength(255)
                    .HasColumnName("ChargerStatus");

                entity.Property(e => e.ConnectorId).HasColumnName("ConnectorId");
                entity.Property(e => e.ConnectorStatus)
                    .HasMaxLength(255)
                    .HasColumnName("ConnectorStatus");
                entity.Property(e => e.ReservationId).HasColumnName("ReservationId");
                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasColumnName("CreatedOn");

                entity.Property(e => e.ModifiedAt)
                    .HasColumnType("datetime")
                    .HasColumnName("ModifiedOn");
                entity.Property(e => e.ReservationExpiryDate)
                    .HasColumnType("datetime")
                    .HasColumnName("ReservationExpiryDate");
                entity.Property(e => e.IdTag)
                    .HasMaxLength(20)
                    .HasColumnName("IdTag");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
