using Microsoft.EntityFrameworkCore;
using MisterTicket.Domain.Enums;
using MisterTicket.Domain.Models;

namespace Infrastucture.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Place> Places { get; set; }
        public DbSet<Zone> Zones { get; set; }
        public DbSet<Seat> Seats { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<EventSeat> EventSeats { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Config de la bdd model ->onModelCreating-> regles supp
            base.OnModelCreating(modelBuilder);

            //parametre max chiffres + apres la virgule
            modelBuilder.Entity<Payment>().Property(price => price.Amount).HasPrecision(6, 2);
            modelBuilder.Entity<Zone>().Property(price => price.Price).HasPrecision(5, 2);

            //regles 1toMany ou ManyToMany ou ManyTo1 sans suppression on cascade
            modelBuilder.Entity<Seat>().HasOne(s => s.Zone).WithMany(z => z.Seats).HasForeignKey(s => s.ZoneId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<Seat>().HasOne(s => s.Place).WithMany(p => p.Seats).HasForeignKey(s => s.PlaceId).OnDelete(DeleteBehavior.NoAction);

            //mm regles mais table intermediaire
            modelBuilder.Entity<Reservation>().HasMany(r => r.EventSeats).WithMany(es => es.Reservations).UsingEntity("EventSeatReservation", r => r.HasOne(typeof(EventSeat)).WithMany().OnDelete(DeleteBehavior.NoAction), l => l.HasOne(typeof(Reservation)).WithMany().OnDelete(DeleteBehavior.NoAction));

            //eviter des duplications de seats, 1 seat -> 3 index, unique pour chaque siege
            modelBuilder.Entity<Seat>().HasIndex(s => new { s.PlaceId, s.Row, s.Number }).IsUnique();
           
        }
    }
}

