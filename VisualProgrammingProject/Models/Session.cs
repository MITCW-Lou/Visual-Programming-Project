using System;
using System.Collections.Generic;
using System.Text;

namespace VisualProgrammingProject.Models
{
    public static class Session
    {
        public static int UserID { get; set; }
        public static int? TenantID { get; set; }
        public static string Username { get; set; } = "";
        public static string Role { get; set; } = "";

        public static void Clear()
        {
            UserID = 0;
            TenantID = null;
            Username = "";
            Role = "";
        }
    }
}
