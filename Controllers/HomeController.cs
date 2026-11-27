using HotelManagement.Booking;
using HotelManagement.Guest;
using HotelManagement.Models;
using HotelManagement.Payment;
using HotelManagement.Room;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace HotelManagement.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly GuestsDbContext _guestsContext;
        private readonly RoomsDbContext _roomsContext;
        private readonly BookingsDbContext _bookingsContext;
        private readonly PaymentsDbContext _paymentsContext;

        public HomeController(
            GuestsDbContext guestsContext,
            RoomsDbContext roomsContext,
            BookingsDbContext bookingsContext,
            PaymentsDbContext paymentsContext)
        {
            _guestsContext = guestsContext;
            _roomsContext = roomsContext;
            _bookingsContext = bookingsContext;
            _paymentsContext = paymentsContext;
        }

        public async Task<IActionResult> Index()
        {
            var rooms = await _roomsContext.Room.ToListAsync();
            var bookings = await _bookingsContext.Booking.ToListAsync();
            var payments = await _paymentsContext.Payment.ToListAsync();

            var viewModel = new DashboardViewModel
            {
                TotalGuests = await _guestsContext.Guests.CountAsync(),
                TotalRooms = rooms.Count,
                AvailableRooms = rooms.Count(r => r.Status != null &&
                    (r.Status.Equals("Available", StringComparison.OrdinalIgnoreCase) ||
                     r.Status.Equals("Vacant", StringComparison.OrdinalIgnoreCase))),
                TotalBookings = bookings.Count,
                TotalRevenue = payments.Sum(p => p.Amount),
                RecentBookings = bookings.OrderByDescending(b => b.Id).Take(5).ToList(),
                RecentPayments = payments.OrderByDescending(p => p.Id).Take(5).ToList()
            };

            viewModel.OccupiedRooms = Math.Max(0, viewModel.TotalRooms - viewModel.AvailableRooms);

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}