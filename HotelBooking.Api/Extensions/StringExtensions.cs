namespace HotelBooking.Api.Extensions
{
	public static class StringExtensions
	{
		public static bool EqualIgnoreCase(this string value, string comparingStr) {
			return string.Equals(value, comparingStr, System.StringComparison.OrdinalIgnoreCase);
		}
	}
}
