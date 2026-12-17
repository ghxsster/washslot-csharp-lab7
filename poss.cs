using System;

namespace WashSlotApp
{
    internal class Program
    {
        public static bool CanBookSlot(int activeBookingsCount, int penaltyPoints, int maxBookings = 2)
        {
            if (activeBookingsCount < maxBookings && penaltyPoints == 0)
            {
                return true;
            }
            return false;
        }

        static void Main(string[] args)
        {
        }
    }
}