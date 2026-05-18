using Reservoom.Exceptions;
using Reservoom.Models;
using System.Configuration;
using System.Data;
using System.Windows;

namespace Reservoom
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            Hotel hotel = new Hotel("Gabron's Hotel");

            try
            {
                hotel.MakeReservation(new Reservation(
                        new RoomID(1, 3),
                        "Gabron",
                        new DateTime(2026, 5, 17),
                        new DateTime(2026, 5, 18)
                    ));

                hotel.MakeReservation(new Reservation(
                        new RoomID(1, 3),
                        "Gabron",
                        new DateTime(2026, 5, 17),
                        new DateTime(2026, 5, 20)
                    ));
            }
            catch (ReservationConflictException)
            {
                throw;
            }

            IEnumerable<Reservation> reservations = hotel.GetReservationsForUser("Gabron");

            base.OnStartup(e);
        }
    }

}
