using Microsoft.EntityFrameworkCore;

namespace SmsProvider.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Message> Messages { get; set; }


        public class Contact
        {
            public Guid Id { get; set; }
            public string Name { get; set; }
            public string PhoneNumber { get; set; }
            public ICollection<Message> Messages { get; set; } = new List<Message>();
        }

        public class Message
        {
            public Guid Id { get; set; }
            public Guid ContactId { get; set; }
            public long MessageId { get; set; }
            public string Content { get; set; }
            public int Status { get; set; }
            public string ResponseContent { get; set; }
            public DateTime DeliverTime { get; set; }
            public Contact Contact { get; set; }
        }

        public enum MessageStatus
        {
            Pending = 0,
            Sent = 1,
            Failed = 2
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Contact>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                      .HasConversion<Guid>()
                      .HasDefaultValueSql("NEWID()");

                entity.Property(e => e.Name)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(e => e.PhoneNumber)
                      .IsRequired()
                      .HasMaxLength(20);

                entity.HasMany(e => e.Messages)
                      .WithOne(m => m.Contact)
                      .HasForeignKey(m => m.ContactId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Message>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                      .HasConversion<Guid>()
                      .HasDefaultValueSql("NEWID()");
                
                entity.Property(e => e.MessageId);

                entity.Property(e => e.Content)
                      .IsRequired();

                entity.Property(e => e.Status)
                      .HasConversion<int>()  // store enum as int
                      .IsRequired();

                entity.Property(e => e.ResponseContent)
                      .HasMaxLength(1000);

                entity.Property(e=>e.DeliverTime)
                .IsRequired(false);
            });
        }
    }
}
