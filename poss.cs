using System;

namespace WashSlotApp
{
    internal class Program
    {
        /// <summary>
        /// Проверяет, может ли проживающий забронировать слот (лимит &lt; 2 и нет активных штрафов).
        /// </summary>
        public static bool CanBookSlot(int activeBookingsCount, int penaltyPoints, int maxBookings = 2)
        {
            // Проверяем, что количество активных броней и штрафных баллов не отрицательное
            if (activeBookingsCount < 0 || penaltyPoints < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(activeBookingsCount), "Количество броней и штрафов не может быть отрицательным.");
            }

            // Проверяем, что допустимый лимит броней задан корректно
            if (maxBookings <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxBookings), "Лимит броней должен быть больше нуля.");
            }

            // Бронирование доступно при соблюдении лимита и отсутствии штрафов
            return activeBookingsCount < maxBookings && penaltyPoints == 0;
        }
	/// <summary>
	/// Проверяет, можно ли начать бронирование.
	/// </summary>
	/// <param name="bookingStart">Время начала бронирования.</param>
	/// <param name="isCancelled">Признак отмены бронирования.</param>
	/// <returns>Возвращает true, если бронирование можно начать.</returns>

	public static bool EvaluateBookingStart(DateTime bookingStart, bool isCancelled)
	{
  	  if (bookingStart < DateTime.Now)
   	 {
     	   throw new ArgumentOutOfRangeException(nameof(bookingStart), "Время начала бронирования не может быть в прошлом.");
    	 }

    return isCancelled ? false : (bookingStart - DateTime.Now).TotalMinutes >= 15;
	}

        static void Main(string[] args)
	{
    	   bool canBook = CanBookSlot(activeBookingsCount: 1, penaltyPoints: 0);
    	   Console.WriteLine($"Доступно бронирование: {canBook}");

    	   bool canStart = EvaluateBookingStart(DateTime.Now.AddMinutes(30), false);
    	   Console.WriteLine($"Можно начать бронирование: {canStart}");
	}
    }
}