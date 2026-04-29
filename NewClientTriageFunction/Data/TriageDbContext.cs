using Microsoft.EntityFrameworkCore;

namespace NewClientTriageFunction.Data;

public class TriageDbContext(DbContextOptions<TriageDbContext> options) : DbContext(options)
{
    public DbSet<ClientData> ClientData => Set<ClientData>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ClientData>(e =>
        {
            e.ToTable("client_data_v2");
            e.Property(x => x.ClientFirstName).HasColumnName("client_firstname");
            e.Property(x => x.ClientLastName).HasColumnName("client_lastname");
            e.Property(x => x.ClientFunding).HasColumnName("client_funding");
            e.Property(x => x.ClientAge).HasColumnName("client_age");
            e.Property(x => x.Q1).HasColumnName("q1");
            e.Property(x => x.Q2).HasColumnName("q2");
            e.Property(x => x.Q3).HasColumnName("q3");
            e.Property(x => x.Q4).HasColumnName("q4");
            e.Property(x => x.Q5).HasColumnName("q5");
            e.Property(x => x.TotalScore).HasColumnName("total_score");
            e.Property(x => x.ClientSource).HasColumnName("client_source");
            e.Property(x => x.TriageAnswer).HasColumnName("triage_answer");
            e.Property(x => x.Prediction).HasColumnName("prediction");
            e.Property(x => x.ClientReason).HasColumnName("client_reason");
            e.Property(x => x.ClientTell).HasColumnName("client_tell");
            e.Property(x => x.ClientHa).HasColumnName("client_ha");
            e.Property(x => x.ClientIp).HasColumnName("client_ip");
            e.Property(x => x.Clinic).HasColumnName("clinic");
        });
    }
}
