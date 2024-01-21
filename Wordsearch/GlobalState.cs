namespace Wordsearch
{
    public static class GlobalState
    {
        public static int? UserId { get; set; }
        public static string UserEmail { get; set; }
        public static string UserFirstName { get; set; }
        public static string UserLastName { get; set; }

        public static void LogOut()
        {
            UserId = null;
            UserEmail = null;
            UserFirstName = null;
            UserLastName = null;
        }
    }
}
