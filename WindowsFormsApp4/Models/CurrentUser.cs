using System;

namespace ShoeStore.Models
{
    public static class CurrentUser
    {
        public static int ID { get; set; }
        public static string Login { get; set; }
        public static string FIO { get; set; }
        public static string Role { get; set; }
        public static bool IsGuest { get; set; } = false;

        public static void Logout()
        {
            ID = 0;
            Login = null;
            FIO = null;
            Role = null;
            IsGuest = false;
        }
    }
}
