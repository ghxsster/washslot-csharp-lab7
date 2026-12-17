using System;

namespace WashSlotApp
{
    internal class Program
    {
        public static bool CanBookSlot(int activeBookingsCount, int penaltyPoints, int maxBookings = 2)
        {
            if (activeBookingsCount < 0 || penaltyPoints < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(activeBookingsCount), "Количество броней и штрафов не может быть отрицательным.");
            }
            if (maxBookings <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxBookings), "Лимит броней должен быть больше нуля.");
            }

            return activeBookingsCount < maxBookings && penaltyPoints == 0;
        }

        static void Main(string[] args)
        {
        }
    }
}