using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalCare.AppData
{
    internal class CurrentUser
    {
        public static Users User { get; set; }

        public static bool IsGuest => User == null;

        public static bool IsAdmin => User?.Roles?.RoleName == "Администратор";

        public static bool IsManager => User?.Roles?.RoleName == "Менеджер";

        public static bool IsUser => User?.Roles?.RoleName == "Пользователь";
    }
}
