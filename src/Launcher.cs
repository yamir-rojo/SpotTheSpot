using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Reflection;
using System.Text;

[assembly: AssemblyTitle("SpotTheSpot")]
[assembly: AssemblyProduct("SpotTheSpot")]
[assembly: AssemblyVersion("1.1.0.0")]

internal static class Program
{
    const string Url1 = "https://raw.githubusercontent.com/SpotX-Official/SpotX/refs/heads/main/run.ps1";
    const string Url2 = "https://spotx-official.github.io/SpotX/run.ps1";

    static readonly string Roaming = Environment.GetEnvironmentVariable("APPDATA") ?? "";
    static readonly string Local = Environment.GetEnvironmentVariable("LOCALAPPDATA") ?? "";
    static readonly string SpotifyDir = Path.Combine(Roaming, "Spotify");
    static readonly string ToolDir = Path.Combine(Local, "SpotTheSpot", "Spicetify");

    static void Title(string s) { Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine(s); Console.ResetColor(); }
    static void Info(string s) { Console.ForegroundColor = ConsoleColor.Gray; Console.WriteLine(s); Console.ResetColor(); }
    static void Warn(string s) { Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine(s); Console.ResetColor(); }

    static int Main(string[] args)
    {
        Console.Title = "SpotTheSpot";
        try { Console.OutputEncoding = Encoding.UTF8; } catch { }
        try { ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072; } catch { }

        string param = null;
        bool skin = true, skinOnly = false;
        if (args.Length > 0)
        {
            // Uso avanzado: SpotTheSpot.exe -new_theme -no_pause [--no-skin]
            var rest = new List<string>();
            foreach (var a in args)
            {
                if (a.Equals("--no-skin", StringComparison.OrdinalIgnoreCase)) skin = false;
                else if (a.Equals("--uninstall", StringComparison.OrdinalIgnoreCase)) { Uninstall(); return Finish(); }
                else if (a.Equals("--skin-only", StringComparison.OrdinalIgnoreCase)) skinOnly = true;
                else rest.Add(a);
            }
            param = string.Join(" ", rest.ToArray());
        }
        else
        {
            Title("==============================================");
            Title("   ✦ SpotTheSpot · parche + piel para Spotify");
            Title("==============================================");
            Console.WriteLine();
            Console.WriteLine("  [1] Instalacion AUTOMATICA + piel SpotTheSpot (recomendada)");
            Console.WriteLine("  [2] Instalacion con tema nuevo (pide confirmaciones) + piel");
            Console.WriteLine("  [3] Instalacion con tema antiguo (v1.2.13) - sin piel");
            Console.WriteLine("  [4] Instalacion para cuenta Premium + piel");
            Console.WriteLine("  [5] Solo aplicar / reaplicar la piel SpotTheSpot");
            Console.WriteLine("  [6] Desinstalar todo (parche y piel)");
            Console.WriteLine("  [0] Salir");
            Console.WriteLine();
            Console.Write("Elige una opcion [1]: ");
            string opt = (Console.ReadLine() ?? "").Trim();
            if (opt == "") opt = "1";
            switch (opt)
            {
                case "1": param = "-confirm_uninstall_ms_spoti -confirm_spoti_recomended_over -podcasts_off -block_update_on -new_theme -adsections_off -lyrics_stat spotify -no_pause"; break;
                case "2": param = "-new_theme -no_pause"; break;
                case "3": param = "-v 1.2.13.661.ga588f749 -confirm_spoti_recomended_over -block_update_on -no_pause"; skin = false; break; // la piel necesita el cliente moderno
                case "4": param = "-premium -new_theme -no_pause"; break;
                case "5": skinOnly = true; break;
                case "6": Uninstall(); return Finish();
                default: return 0;
            }
        }

        try
        {
            if (!skinOnly)
            {
                // SpotX necesita el cliente "limpio" (con xpui.spa). Si quedo una piel anterior o un estado a medias,
                // se repara aqui para que el .exe funcione igual desde cualquier carpeta y en cualquier equipo.
                string spa = Path.Combine(SpotifyDir, "Apps", "xpui.spa");
                bool alreadyPatched = false;
                if (File.Exists(Path.Combine(SpotifyDir, "Spotify.exe")) && !File.Exists(spa))
                {
                    Info("Quitando la piel anterior antes de parchear...");
                    KillSpotify();
                    try { RestoreClient(); } catch (Exception ex) { Info("(" + ex.Message + ")"); }
                    if (File.Exists(spa) && !File.Exists(Path.Combine(SpotifyDir, "Apps", "xpui.bak")) &&
                        (File.Exists(Path.Combine(SpotifyDir, "Spotify.bak")) || File.Exists(Path.Combine(SpotifyDir, "chrome_elf.dll.bak"))))
                        alreadyPatched = true; // el parche de SpotX ya esta puesto: solo faltaba retirar la piel
                    if (!File.Exists(spa))
                    {
                        Warn("El cliente de Spotify esta incompleto: se reinstalara automaticamente (tu sesion se conserva).");
                        ResetClient();
                    }
                }
                if (alreadyPatched) Info("SpotX ya estaba aplicado en este Spotify; se conserva el parche y se reaplica la piel.");
                else RunSpotX(param);
            }

            if (skin)
            {
                Console.WriteLine();
                Title("Aplicando la piel SpotTheSpot...");
                if (ApplySkin()) { Title("Piel aplicada. Abriendo Spotify..."); LaunchSpotify(); }
            }
            else if (!skinOnly) LaunchSpotify();
        }
        catch (Exception ex)
        {
            Warn("Error: " + ex.Message);
        }
        return Finish();
    }

    // ---------------------------------------------------------------- SpotX

    static void RunSpotX(string param)
    {
        string dir = Path.Combine(Path.GetTempPath(), "SpotTheSpot_" + Guid.NewGuid().ToString("N").Substring(0, 8));
        Directory.CreateDirectory(dir);
        string script = Path.Combine(dir, "run.ps1");
        try
        {
            string text = GetScript(ref param);
            File.WriteAllText(script, text, new UTF8Encoding(true)); // BOM para PowerShell 5.1
            var psi = new ProcessStartInfo
            {
                FileName = Path.Combine(Environment.GetEnvironmentVariable("SystemRoot") ?? @"C:\Windows",
                    @"System32\WindowsPowerShell\v1.0\powershell.exe"),
                Arguments = "-NoProfile -ExecutionPolicy Bypass -File \"" + script + "\" " + param,
                UseShellExecute = false
            };
            Console.WriteLine();
            using (var p = Process.Start(psi)) { p.WaitForExit(); }
        }
        finally
        {
            try { Directory.Delete(dir, true); } catch { }
        }
    }

    // Igual que los .bat originales: intenta la ultima version online (GitHub, luego espejo)
    // y si no hay red usa la copia incrustada en el .exe.
    static string GetScript(ref string param)
    {
        Info("Buscando la ultima version de SpotX...");
        string t = Download(Url1);
        if (t == null) { t = Download(Url2); if (t != null) param += " -m"; }
        if (t != null) { Info("Usando la version online."); return Localize(t); }
        Warn("Sin conexion al repositorio: usando la copia incluida en el .exe.");
        using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("run.ps1"))
        using (var r = new StreamReader(s, Encoding.UTF8))
            return Localize(r.ReadToEnd());
    }

    // El archivo de idioma espanol de SpotX deja sin traducir los textos de Microsoft Defender: se traducen aqui.
    static string Localize(string script)
    {
        const string marker = "$lang = CallLang -clg $langCode";
        if (script.IndexOf(marker, StringComparison.Ordinal) < 0) return script;
        string nl = Environment.NewLine;
        string fix = marker + nl +
            "if ($langCode -eq 'es') {" + nl +
            "    $lang.DefenderPrompt = '¿Añadir exclusiones a Microsoft Defender para evitar falsos positivos? [Y/N]'" + nl +
            "    $lang.DefenderAdded  = 'Exclusiones añadidas a Microsoft Defender'" + nl +
            "    $lang.DefenderFailed = 'No se añadieron las exclusiones de Microsoft Defender'" + nl +
            "}";
        return script.Replace(marker, fix);
    }

    static string Download(string url)
    {
        try
        {
            var req = (HttpWebRequest)WebRequest.Create(url);
            req.Timeout = 15000;
            req.UserAgent = "SpotTheSpot";
            using (var resp = req.GetResponse())
            using (var r = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
            {
                string s = r.ReadToEnd();
                return s.Length > 10000 ? s : null;
            }
        }
        catch { return null; }
    }

    // ---------------------------------------------------------------- Piel (Spicetify + tema SpotTheSpot)

    static bool ApplySkin()
    {
        string spotifyExe = Path.Combine(SpotifyDir, "Spotify.exe");
        if (!File.Exists(spotifyExe))
        {
            Warn("No encuentro Spotify en " + SpotifyDir + ". La piel necesita el Spotify de escritorio instalado.");
            return false;
        }
        KillSpotify();
        ExtractResources("Spicetify/", ToolDir);

        string cli = Path.Combine(ToolDir, "spicetify.exe");
        string config = SpicetifyRun("-c").Trim().Trim('"');
        if (!(Path.IsPathRooted(config) && config.Length > 2 && config[1] == (char)58))
            throw new InvalidOperationException("Spicetify no devolvio una ruta de configuracion valida.");
        string configDir = Path.GetDirectoryName(config);

        // Spicetify necesita el archivo de preferencias de Spotify; en una instalacion nueva aun no existe.
        string prefs = Path.Combine(SpotifyDir, "prefs");
        if (!File.Exists(prefs)) File.WriteAllText(prefs, "");

        ExtractResources("Skin/", configDir);
        SpicetifyRun("config", "spotify_path", SpotifyDir, "prefs_path", prefs);

        // Siempre se parte del cliente parcheado por SpotX y sin Spicetify: si ya habia piel se retira primero
        // (asi tambien se evita el error "version de Spotify y de la copia no coinciden" tras una actualizacion).
        Func<bool> pristine = () => File.Exists(Path.Combine(SpotifyDir, "Apps", "xpui.spa")) &&
                                    !File.Exists(Path.Combine(SpotifyDir, "Apps", "xpui", "xpui.js"));
        if (!pristine())
        {
            RestoreClient();
            if (!pristine()) throw new InvalidOperationException("No se pudo retirar la piel anterior; vuelve a ejecutar la instalacion automatica.");
        }
        // Cualquier copia de seguridad previa es de otro estado: se descarta.
        TryDelete(Path.Combine(configDir, "Backup"));
        TryDelete(Path.Combine(configDir, "Extracted"));
        RefreshAppsFolder();

        SpicetifyRun("config", "current_theme", "SpotTheSpot", "color_scheme", "Retro",
            "inject_css", "1", "replace_colors", "1", "custom_apps", "spotthespot",
            "disable_sentry", "0", "disable_ui_logging", "0");
        try { SpicetifyRun("backup", "apply", "--no-restart"); }
        catch (Exception ex)
        {
            if (ex.Message.IndexOf("raw assets", StringComparison.OrdinalIgnoreCase) < 0) throw;
            Warn("Spicetify no pudo escribir en la carpeta de Spotify; aplicando por una carpeta intermedia...");
            ApplyViaStage(configDir, prefs);
        }

        if (!File.Exists(Path.Combine(SpotifyDir, "Apps", "xpui", "spicetify-routes-spotthespot.js")))
            throw new InvalidOperationException("Spicetify no genero la pagina de SpotTheSpot.");

        // Acento azul tambien en la pantalla de inicio de sesion / QR.
        string loginCss = Path.Combine(SpotifyDir, "Apps", "login", "login.css");
        if (File.Exists(loginCss) && !File.ReadAllText(loginCss).Contains("SpotTheSpot colors"))
        {
            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("LoginAccent.css"))
            using (var r = new StreamReader(s, Encoding.UTF8))
                File.AppendAllText(loginCss, "\n" + r.ReadToEnd());
        }
        return true;
    }

    // Devuelve el cliente al estado "solo SpotX". Spicetify se niega a restaurar si la version de Spotify
    // cambio respecto a su copia, asi que en ese caso se restaura a mano desde su carpeta Backup.
    static void RestoreClient()
    {
        try { SpicetifyRun("restore"); return; }
        catch (Exception ex) { Info("Restauracion manual (" + ex.Message.Split((char)10)[0].Trim() + ")"); }
        string backup = Path.Combine(Path.GetDirectoryName(SpicetifyRun("-c").Trim().Trim('"')), "Backup");
        string apps = Path.Combine(SpotifyDir, "Apps");
        if (!Directory.Exists(backup)) throw new InvalidOperationException("No hay copia de seguridad de Spicetify.");
        foreach (var spa in Directory.GetFiles(backup, "*.spa"))
            File.Copy(spa, Path.Combine(apps, Path.GetFileName(spa)), true);
        TryDelete(Path.Combine(apps, "xpui"));
        TryDelete(Path.Combine(apps, "login"));
    }

    // En algunos equipos Spicetify falla con "Failed to copy raw assets ... Apps: is a directory" si se reutiliza
    // la carpeta Apps de siempre; recrearla (con los mismos .spa) lo evita.
    static void RefreshAppsFolder()
    {
        string apps = Path.Combine(SpotifyDir, "Apps"), old = apps + "_old";
        TryDelete(old);
        Directory.Move(apps, old);
        try
        {
            Directory.CreateDirectory(apps);
            foreach (var f in Directory.GetFiles(old)) File.Copy(f, Path.Combine(apps, Path.GetFileName(f)));
        }
        catch
        {
            TryDelete(apps);
            Directory.Move(old, apps);
            throw;
        }
        TryDelete(old);
    }

    // Plan B: aplica la piel sobre una copia de la carpeta Apps y luego vuelca el resultado en la real.
    static void ApplyViaStage(string configDir, string prefs)
    {
        string stage = Path.Combine(Local, "SpotTheSpot", "stage", "Spotify");
        TryDelete(Path.Combine(Local, "SpotTheSpot", "stage"));
        string stageApps = Path.Combine(stage, "Apps");
        Directory.CreateDirectory(stageApps);
        string apps = Path.Combine(SpotifyDir, "Apps");
        foreach (var f in Directory.GetFiles(apps)) File.Copy(f, Path.Combine(stageApps, Path.GetFileName(f)));
        File.WriteAllText(Path.Combine(stage, "Spotify.exe"), "stub");
        string stagePrefs = Path.Combine(stage, "prefs");
        File.Copy(prefs, stagePrefs, true);
        try
        {
            TryDelete(Path.Combine(configDir, "Backup"));
            TryDelete(Path.Combine(configDir, "Extracted"));
            SpicetifyRun("config", "spotify_path", stage, "prefs_path", stagePrefs);
            SpicetifyRun("backup", "apply", "--no-restart");
        }
        finally
        {
            SpicetifyRun("config", "spotify_path", SpotifyDir, "prefs_path", prefs);
        }
        foreach (var f in Directory.GetFiles(apps)) File.Delete(f);
        foreach (var d in Directory.GetDirectories(apps)) TryDelete(d);
        CopyDirectory(stageApps, apps);
        TryDelete(Path.Combine(Local, "SpotTheSpot", "stage"));
    }

    static void CopyDirectory(string from, string to)
    {
        Directory.CreateDirectory(to);
        foreach (var f in Directory.GetFiles(from)) File.Copy(f, Path.Combine(to, Path.GetFileName(f)), true);
        foreach (var d in Directory.GetDirectories(from)) CopyDirectory(d, Path.Combine(to, Path.GetFileName(d)));
    }

    static string SpicetifyRun(params string[] arguments)
    {
        string cli = Path.Combine(ToolDir, "spicetify.exe");
        if (!File.Exists(cli)) ExtractResources("Spicetify/", ToolDir);
        var sb = new StringBuilder();
        foreach (var a in arguments) { if (sb.Length > 0) sb.Append(' '); sb.Append('"').Append(a).Append('"'); }
        var psi = new ProcessStartInfo(cli, sb.ToString())
        {
            UseShellExecute = false, CreateNoWindow = true,
            RedirectStandardOutput = true, RedirectStandardError = true,
            WorkingDirectory = ToolDir
        };
        using (var p = Process.Start(psi))
        {
            string err = null;
            p.ErrorDataReceived += (s, e) => { if (e.Data != null) err += e.Data + "\n"; };
            p.BeginErrorReadLine();
            string output = p.StandardOutput.ReadToEnd();
            p.WaitForExit();
            if (p.ExitCode != 0)
            {
                string d = (string.IsNullOrWhiteSpace(err) ? output : err).Trim();
                if (d.Length > 600) d = d.Substring(d.Length - 600);
                throw new InvalidOperationException("spicetify " + arguments[0] + " fallo. " + d);
            }
            return output;
        }
    }

    static void ExtractResources(string prefix, string targetRoot)
    {
        var asm = Assembly.GetExecutingAssembly();
        foreach (var name in asm.GetManifestResourceNames())
        {
            if (!name.StartsWith(prefix, StringComparison.Ordinal)) continue;
            string output = Path.Combine(targetRoot, name.Substring(prefix.Length).Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            using (var src = asm.GetManifestResourceStream(name))
            {
                if (File.Exists(output) && new FileInfo(output).Length == src.Length && prefix == "Spicetify/") continue;
                string tmp = output + ".new";
                using (var dst = File.Create(tmp)) src.CopyTo(dst);
                if (File.Exists(output)) File.Delete(output);
                File.Move(tmp, output);
            }
        }
    }

    static void LaunchSpotify()
    {
        Process.Start(new ProcessStartInfo(Path.Combine(SpotifyDir, "Spotify.exe"))
        { UseShellExecute = true, WorkingDirectory = SpotifyDir });
    }

    static void KillSpotify()
    {
        foreach (var p in Process.GetProcessesByName("Spotify"))
        {
            try { p.Kill(); p.WaitForExit(3000); } catch { }
            p.Dispose();
        }
    }

    // Borra el cliente de Spotify (menos la carpeta de usuario y las preferencias) para que SpotX lo instale limpio.
    static void ResetClient()
    {
        KillSpotify();
        try
        {
            foreach (var f in Directory.GetFiles(SpotifyDir))
            {
                string n = Path.GetFileName(f);
                if (n.Equals("prefs", StringComparison.OrdinalIgnoreCase)) continue;
                try { File.Delete(f); } catch (Exception ex) { Info("No se pudo borrar " + n + ": " + ex.Message); }
            }
            foreach (var d in Directory.GetDirectories(SpotifyDir))
            {
                if (Path.GetFileName(d).Equals("Users", StringComparison.OrdinalIgnoreCase)) continue;
                TryDelete(d);
            }
        }
        catch (Exception ex) { Info("ResetClient: " + ex.Message); }
        Info("Cliente limpiado.");
        string cfg = Path.Combine(Roaming, "spicetify");
        TryDelete(Path.Combine(cfg, "Backup"));
        TryDelete(Path.Combine(cfg, "Extracted"));
    }

    static void TryDelete(string dir) { try { if (Directory.Exists(dir)) Directory.Delete(dir, true); } catch { } }

    // ---------------------------------------------------------------- Desinstalar

    static void Uninstall()
    {
        try
        {
            if (File.Exists(Path.Combine(SpotifyDir, "Apps", "xpui", "xpui.js")) &&
                !File.Exists(Path.Combine(SpotifyDir, "Apps", "xpui.spa")))
            {
                KillSpotify();
                RestoreClient();
                Console.WriteLine("Piel retirada.");
            }
        }
        catch (Exception ex) { Warn("No se pudo retirar la piel: " + ex.Message); }

        string sp = SpotifyDir;
        Restore(sp, "chrome_elf.dll.bak", "chrome_elf.dll");
        Restore(sp, "Spotify.dll.bak", "Spotify.dll");
        Restore(sp, "Spotify.bak", "Spotify.exe");
        Restore(sp, Path.Combine("Apps", "xpui.bak"), Path.Combine("Apps", "xpui.spa"));
        try
        {
            foreach (var d in Directory.GetDirectories(Path.GetTempPath(), "SpotX_Temp*"))
                try { Directory.Delete(d, true); } catch { }
        }
        catch { }
        Console.WriteLine("Parche eliminado correctamente.");
    }

    static void Restore(string root, string bak, string target)
    {
        string b = Path.Combine(root, bak), t = Path.Combine(root, target);
        if (!File.Exists(b)) return;
        try { if (File.Exists(t)) File.Delete(t); File.Move(b, t); Console.WriteLine("Restaurado: " + target); }
        catch (Exception ex) { Console.WriteLine("No se pudo restaurar " + target + ": " + ex.Message); }
    }

    static int Finish()
    {
        Console.WriteLine();
        Console.Write("Pulsa una tecla para cerrar...");
        try { Console.ReadKey(true); } catch { }
        return 0;
    }
}
