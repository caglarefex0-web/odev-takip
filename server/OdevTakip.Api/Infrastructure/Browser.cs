using System.Diagnostics;

namespace OdevTakip.Api.Infrastructure;

public static class Browser
{
    /// <summary>Varsayılan tarayıcıda adresi açar; açamazsa sessizce geçer (adres konsolda yazılı).</summary>
    public static void Open(string url)
    {
        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch
        {
            /* tarayıcı açılamazsa kullanıcı adresi konsoldan kopyalayabilir */
        }
    }
}
