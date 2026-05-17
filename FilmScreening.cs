using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace DZ12Collection.Structures
{
    public struct FilmScreening
    {
        // Приватные поля
        private string filmName;
        private string hallNumber;
        private DateTime screeningDateTime;
        private int totalSeats;
        private double ticketPrice;

        public FilmScreening(string filmName, string hallNumber, DateTime screeningDateTime, int totalSeats, double ticketPrice)
        {
            this.filmName = filmName;
            this.hallNumber = hallNumber;
            this.screeningDateTime = screeningDateTime;
            this.totalSeats = totalSeats;
            this.ticketPrice = ticketPrice;
        }
        public string FilmName
        {
            get { return filmName; }
            set { filmName = value; }
        }

        public string HallNumber
        {
            get { return hallNumber; }
            set { hallNumber = value; }
        }

        public DateTime ScreeningDateTime
        {
            get { return screeningDateTime; }
            set { screeningDateTime = value; }
        }

        public int TotalSeats
        {
            get { return totalSeats; }
            set { totalSeats = value; }
        }

        public double TicketPrice
        {
            get { return ticketPrice; }
            set { ticketPrice = value; }
        }
        public string Info
        {
            get
            {
                return string.Format("Фильм: {0}, Зал: {1}, Дата и время: {2}, Мест в зале: {3}, Цена билета: {4} руб.",
                    filmName, hallNumber, screeningDateTime.ToString("dd.MM.yyyy HH:mm"), totalSeats, ticketPrice);
            }
        }
        public double CalculateRevenue(int attendanceCount = 0)
        {
            if (attendanceCount <= 0)
            {
                return totalSeats * ticketPrice;
            }
            return attendanceCount * ticketPrice;
        }

        public override string ToString()
        {
            return Info;
        }
    }
}
