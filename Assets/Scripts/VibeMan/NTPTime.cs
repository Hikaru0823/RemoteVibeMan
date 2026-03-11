using System;
using System.Net.Sockets;
using System.Net;
public class NTPTime
{
    /// <summary>
    /// NTP サーバーよりサーバー時刻を取得
    /// </summary>
    public static bool TryGet(out DateTime utcNow, int timeoutMs = 500)
    {
        try
        {
            const string NTP_SERVER = "210.173.160.27";
            const int NTP_PORT = 123;

            using (var client = new UdpClient())
            {
                client.Client.ReceiveTimeout = timeoutMs;

                var endp = new IPEndPoint(System.Net.IPAddress.Parse(NTP_SERVER), NTP_PORT);

                // 1. 送信
                byte[] req = new byte[48];
                req[0] = 0xB;
                client.Send(req, req.Length, endp);

                // 2. 受信
                var resp = client.Receive(ref endp);

                // 3. 解析
                uint sec = (uint)(resp[40] << 24 | resp[41] << 16 | resp[42] << 8 | resp[43]);
                utcNow = new DateTime(1900, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(sec);
                return true;
            }
        }
        catch (Exception ex)
        {
            utcNow = DateTime.UtcNow;      // フォールバック
            return false;
        }
    }
    public static DateTime Get()
    {
        // windows 標準だから重そう
        //const string NTP_SERVER = "time.windows.com";
        // DNS サーバーを通さない方が、より取得成功率が上がる
        //const string NTP_SERVER = "ntp.jst.mfeed.ad.jp";
        const string NTP_SERVER = "210.173.160.27";
        const int NTP_PORT = 123;
        // NTPサーバーへの接続用 UDP 生成
        System.Net.Sockets.UdpClient objSck;
        System.Net.IPEndPoint ipAny = new System.Net.IPEndPoint(System.Net.IPAddress.Any, 0);
        objSck = new System.Net.Sockets.UdpClient(ipAny);
        // リクエスト送信
        byte[] sdat = new byte[48];
        sdat[0] = 0xB;
        objSck.Send(sdat, sdat.Length, NTP_SERVER, NTP_PORT);
        // 日時データ受信
        byte[] rdat = objSck.Receive(ref ipAny);
        // 1900/1/1 からの経過秒数
        uint from19000101 = (uint)(rdat[40] << 24 | rdat[41] << 16 | rdat[42] << 8 | rdat[43]);
        // UTC Time
        DateTime dt = new DateTime(1900, 1, 1).AddSeconds(from19000101);
        return dt;
    }
}