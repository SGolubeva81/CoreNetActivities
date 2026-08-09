namespace CSharp.Activity.Profile
{
    /// <summary>
    ///	Definition of Zodiac sign class.
    /// </summary>
    public class Zodiac
    {
        // Static instances of zodiacs signs
        public static Zodiac ARIES = new(3, 21, 4, 19, "Aries");
        public static Zodiac TAURUS = new(4, 20, 5, 20, "Taurus");
        public static Zodiac GEMINI = new(5, 21, 6, 20, "Gemini");
        public static Zodiac CANCER = new(6, 21, 7, 22, "Cancer");
        public static Zodiac LEO = new(7, 23, 8, 22, "Leo");
        public static Zodiac VIRGO = new(8, 23, 9, 22, "Virgo");
        public static Zodiac LIBRA = new(9, 23, 10, 22, "Libra");
        public static Zodiac SCORPIO = new(10, 23, 11, 21, "Scorpio");
        public static Zodiac SAGITTARIUS = new(11, 22, 12, 21, "Sagittarius");
        public static Zodiac CAPRICORN = new(12, 22, 1, 19, "Capricorn");
        public static Zodiac AQUARIUS = new(1, 20, 2, 18, "Aquarius");
        public static Zodiac PISCES = new(2, 19, 3, 20, "Pisces");

        /// <summary>
        /// Property to return the Start Date
        /// </summary>
        public int StartDate { get; private set; }

        /// <summary>
        /// Property to return the End Date
        /// </summary>
        public int EndDate { get; private set; }

        /// <summary>
        /// Property to return the Start Month
        /// </summary>
        public int StartMonth { get; private set; }

        /// <summary>
        /// Property to return the End Month
        /// </summary>
        public int EndMonth { get; private set; }

        /// <summary>
        /// Property to return the zodiac Star Sign name
        /// </summary>
        public string StarSign { get; private set; }

        /// <summary>
        /// Constructor to initialize the zodiac objects.
        /// </summary>
        /// <param name="startMonth">start month</param>
        /// <param name="startDate">start date</param>
        /// <param name="endMonth">end month</param>
        /// <param name="endDate">end date</param>
        /// <param name="starSign">zodiac star sign</param>
        private Zodiac(int startMonth, int startDate, int endMonth, int endDate, string starSign)
        {
            this.StartMonth = startMonth;
            this.StartDate = startDate;
            this.EndMonth = endMonth;
            this.EndDate = endDate;
            this.StarSign = starSign;
        }

        /// <summary>
        /// Method to accept the birth date and return the corresponding Zodiac sign
        /// </summary>
        /// <param name="birthDate">Birth Date</param>
        /// <returns></returns>
        public static Zodiac GetZodiacSign(DateTime birthDate)
        {
            #region Activity 1.1
            // TODO: Given the birth date, return the corresponding
            // zodiac sign or null if the date does not have a corresponding zodiac sign.
            // Refer to the constants above for the zodiac sign values.
            // You may declare additional local variables if necessary to accomplish this activity.
            // HINT: Make use of the 'return' keyword

            int month = birthDate.Month;  // month of birth
            int day = birthDate.Day;      // date of birth

            switch (month)
            {
                case 3:
                    if (day >= 21) return ARIES;
                    break;
                case 4:
                    if (day <= 19) return ARIES;
                    if (day >= 20) return TAURUS;
                    break;
                case 5:
                    if (day <= 20) return TAURUS;
                    if (day >= 21) return GEMINI;
                    break;
                case 6:
                    if (day <= 20) return GEMINI;
                    if (day >= 21) return CANCER;
                    break;
                case 7:
                    if (day <= 22) return CANCER;
                    if (day >= 23) return LEO;
                    break;
                case 8:
                    if (day <= 22) return LEO;
                    if (day >= 23) return VIRGO;
                    break;
                case 9:
                    if (day <= 22) return VIRGO;
                    if (day >= 23) return LIBRA;
                    break;
                case 10:
                    if (day <= 22) return LIBRA;
                    if (day >= 23) return SCORPIO;
                    break;
                case 11:
                    if (day <= 21) return SCORPIO;
                    if (day >= 22) return SAGITTARIUS;
                    break;
                case 12:
                    if (day <= 21) return SAGITTARIUS;
                    if (day >= 22) return CAPRICORN;
                    break;
                case 1:
                    if (day <= 19) return CAPRICORN;
                    if (day >= 20) return AQUARIUS;
                    break;
                case 2:
                    if (day <= 18) return AQUARIUS;
                    if (day >= 19) return PISCES;
                    break;
            }

            #endregion

            return null; // default behaviour
        }
    }
}