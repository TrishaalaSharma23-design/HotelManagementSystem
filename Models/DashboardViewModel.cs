using HotelManagement.Booking;
using HotelManagement.Payment;

namespace HotelManagement.Models
{
    public class DashboardViewModel
    {
        public int TotalGuests { get; set; }
        public int TotalRooms { get; set; }
        public int AvailableRooms { get; set; }
        public int OccupiedRooms { get; set; }
        public int TotalBookings { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<Bookings> RecentBookings { get; set; } = new();
        public List<Payments> RecentPayments { get; set; } = new();
    }
}