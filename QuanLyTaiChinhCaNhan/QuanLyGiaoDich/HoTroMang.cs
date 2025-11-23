
using System.Net.NetworkInformation;

namespace QuanLyTaiChinhCaNhan
{
    public static class HoTroMang
    {
        public static bool KiemTraKetNoiInternet()
        {
            try
            {
                using (var ping = new Ping())
                {
                    var reply = ping.Send("8.8.8.8", 1000);
                    return reply.Status == IPStatus.Success;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}