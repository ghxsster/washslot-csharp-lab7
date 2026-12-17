using System;

namespace WashSlotApp
{
    internal class Program
    {
        public static bool CanBookSlot(int activeBookingsCount, int penaltyPoints, int maxBookings = 2)
        {
            return activeBookingsCount < maxBookings && penaltyPoints == 0;
        }

        static void Main(string[] args)
        {
        }
    }
}