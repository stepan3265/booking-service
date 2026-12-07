using BookingService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingService.Infrastructure.Persistence.Configurations;

public class EventSeatConfiguration : IEntityTypeConfiguration<EventSeat>
{
    public void Configure(EntityTypeBuilder<EventSeat> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Status).HasConversion<string>().HasMaxLength(20);

        // В PostgreSQL это системная колонка xmin: она меняется при каждом UPDATE строки.
        // EF Core добавляет её в WHERE при сохранении, поэтому одновременная бронь
        // одного места двумя запросами закончится DbUpdateConcurrencyException у второго.
        builder.Property(s => s.Version).IsRowVersion();

        builder.HasOne(s => s.Seat)
            .WithMany()
            .HasForeignKey(s => s.SeatId)
            .OnDelete(DeleteBehavior.Restrict);

        // Одно физическое место встречается в мероприятии только один раз
        builder.HasIndex(s => new { s.EventId, s.SeatId }).IsUnique();
    }
}
