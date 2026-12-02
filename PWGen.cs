// PWGen – Passwort-Generator (WinForms, .NET Framework 4.x)
// Copyright © 2026 René Leitner
// SPDX-License-Identifier: Apache-2.0 OR MIT
// Kompilieren: siehe build.ps1
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: System.Reflection.AssemblyTitle("PWGen – Password Generator")]
[assembly: System.Reflection.AssemblyProduct("PWGen")]
[assembly: System.Reflection.AssemblyCompany("René Leitner")]
[assembly: System.Reflection.AssemblyCopyright("Copyright © 2026 René Leitner")]
[assembly: System.Reflection.AssemblyVersion("1.4.2.0")]
[assembly: System.Reflection.AssemblyFileVersion("1.4.2.0")]

namespace PWGen
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    static class Generator
    {
        public const string Upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        public const string Lower = "abcdefghijklmnopqrstuvwxyz";
        public const string Digits = "0123456789";
        public const string Symbols = "!@#$%^&*()-_=+[]{};:,.<>?/~";
        public const string Ambiguous = "0O1lI|`'\"";

        static readonly RNGCryptoServiceProvider Rng = new RNGCryptoServiceProvider();

        // Kryptografisch sichere Zufallszahl in [0, max) ohne Modulo-Bias
        public static int NextInt(int max)
        {
            if (max <= 0) throw new ArgumentOutOfRangeException("max");
            uint limit = uint.MaxValue - (uint.MaxValue % (uint)max);
            byte[] buf = new byte[4];
            uint v;
            do
            {
                Rng.GetBytes(buf);
                v = BitConverter.ToUInt32(buf, 0);
            } while (v >= limit);
            return (int)(v % (uint)max);
        }

        // Sonderzeichen, die auf DE (QWERTZ) und US (QWERTY) auf derselben Taste liegen
        public const string LayoutSafeSymbols = "!$%,.";

        // true, wenn das Zeichen auf DE- und US-Tastatur mit derselben Taste getippt wird.
        // Y/Z sind vertauscht, die meisten Sonderzeichen liegen woanders.
        public static bool IsLayoutSafe(char c)
        {
            if (c == 'y' || c == 'Y' || c == 'z' || c == 'Z') return false;
            if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9')) return true;
            return LayoutSafeSymbols.IndexOf(c) >= 0;
        }

        public static string Filter(string chars, bool excludeAmbiguous)
        {
            return Filter(chars, excludeAmbiguous, false);
        }

        public static string Filter(string chars, bool excludeAmbiguous, bool layoutSafe)
        {
            var sb = new StringBuilder();
            foreach (char c in chars)
            {
                if (layoutSafe && !IsLayoutSafe(c)) continue;
                if (excludeAmbiguous && Ambiguous.IndexOf(c) >= 0) continue;
                if (char.IsWhiteSpace(c)) continue;
                if (sb.ToString().IndexOf(c) >= 0) continue;
                sb.Append(c);
            }
            return sb.ToString();
        }

        // Jede gewählte Gruppe kommt mindestens einmal vor, Rest zufällig, danach gemischt.
        public static string Generate(int length, List<string> groups)
        {
            var all = new StringBuilder();
            foreach (var g in groups) all.Append(g);
            string pool = Filter(all.ToString(), false);

            var result = new List<char>(length);
            if (length >= groups.Count)
                foreach (var g in groups) result.Add(g[NextInt(g.Length)]);
            while (result.Count < length) result.Add(pool[NextInt(pool.Length)]);

            // Fisher-Yates-Shuffle
            for (int i = result.Count - 1; i > 0; i--)
            {
                int j = NextInt(i + 1);
                char t = result[i]; result[i] = result[j]; result[j] = t;
            }
            return new string(result.ToArray());
        }
    }

    // --- Übersetzungen ------------------------------------------------------------
    class Language
    {
        public string Code, Name;
        public Dictionary<string, string> Text;
        public Language(string code, string name, Dictionary<string, string> text) { Code = code; Name = name; Text = text; }
        public override string ToString() { return Name; }
    }

    static class Strings
    {
        public static readonly List<Language> All = new List<Language>
        {
            new Language("en", "English", new Dictionary<string, string>
            {
                {"Title", "PWGen – Password Generator"},
                {"Length", "Length"},
                {"Chars", "Characters"},
                {"Upper", "Uppercase (A-Z)"},
                {"Lower", "Lowercase (a-z)"},
                {"Digits", "Digits (0-9)"},
                {"Symbols", "Symbols"},
                {"Ambiguous", "Exclude look-alike characters (0 O 1 l I …)"},
                {"Layout", "Only characters identical on German and US keyboards"},
                {"LayoutTip", "Only allows characters that are on the same key on German (QWERTZ)\nand US (QWERTY) keyboards: a-x, A-X (no Y/Z), 0-9 and {0}\nThe password then works even with the wrong keyboard layout\n(BIOS, console, RDP, first logon …)."},
                {"Custom", "Custom characters:"},
                {"AutoClear", "Clear clipboard after 30 seconds"},
                {"Regenerate", "Regenerate"},
                {"Copy", "Copy"},
                {"GenCopy", "Generate && Copy"},
                {"NoGroup", "Please select at least one character set."},
                {"Strength", "Strength: {0}  ·  approx. {1:0} bits of entropy  ·  {2} possible characters"},
                {"Weak", "Weak"}, {"Medium", "Medium"}, {"Good", "Good"}, {"Strong", "Strong"}, {"VeryStrong", "Very strong"},
                {"Copied", "✔ Copied to clipboard"},
                {"CopiedClear", " (cleared in 30 s)"},
                {"CopyFailed", "Copy failed: "},
                {"Cleared", "Clipboard cleared"},
            }),
            new Language("de", "Deutsch", new Dictionary<string, string>
            {
                {"Title", "PWGen – Passwort-Generator"},
                {"Length", "Länge"},
                {"Chars", "Zeichen"},
                {"Upper", "Großbuchstaben (A-Z)"},
                {"Lower", "Kleinbuchstaben (a-z)"},
                {"Digits", "Ziffern (0-9)"},
                {"Symbols", "Sonderzeichen"},
                {"Ambiguous", "Verwechselbare Zeichen ausschließen (0 O 1 l I …)"},
                {"Layout", "Nur Zeichen, die auf DE- und US-Tastatur gleich sind"},
                {"LayoutTip", "Erlaubt nur Zeichen, die auf QWERTZ (DE) und QWERTY (US) auf derselben Taste liegen:\na-x, A-X (ohne Y/Z), 0-9 sowie {0}\nSo funktioniert das Passwort auch bei falsch eingestelltem Tastaturlayout\n(BIOS, Konsole, RDP, Erst-Anmeldung …)."},
                {"Custom", "Eigene Zeichen:"},
                {"AutoClear", "Zwischenablage nach 30 Sekunden leeren"},
                {"Regenerate", "Neu generieren"},
                {"Copy", "Kopieren"},
                {"GenCopy", "Generieren && Kopieren"},
                {"NoGroup", "Bitte mindestens eine Zeichengruppe auswählen."},
                {"Strength", "Stärke: {0}  ·  ca. {1:0} Bit Entropie  ·  {2} mögliche Zeichen"},
                {"Weak", "Schwach"}, {"Medium", "Mittel"}, {"Good", "Gut"}, {"Strong", "Stark"}, {"VeryStrong", "Sehr stark"},
                {"Copied", "✔ In die Zwischenablage kopiert"},
                {"CopiedClear", " (wird in 30 s geleert)"},
                {"CopyFailed", "Kopieren fehlgeschlagen: "},
                {"Cleared", "Zwischenablage geleert"},
            }),
            new Language("fr", "Français", new Dictionary<string, string>
            {
                {"Title", "PWGen – Générateur de mots de passe"},
                {"Length", "Longueur"},
                {"Chars", "Caractères"},
                {"Upper", "Majuscules (A-Z)"},
                {"Lower", "Minuscules (a-z)"},
                {"Digits", "Chiffres (0-9)"},
                {"Symbols", "Symboles"},
                {"Ambiguous", "Exclure les caractères ambigus (0 O 1 l I …)"},
                {"Layout", "Uniquement caractères identiques clavier DE et US"},
                {"LayoutTip", "N'autorise que les caractères situés sur la même touche des claviers\nallemand (QWERTZ) et américain (QWERTY) : a-x, A-X (sans Y/Z), 0-9 et {0}\nLe mot de passe fonctionne ainsi même avec une mauvaise disposition\ndu clavier (BIOS, console, RDP, première connexion …)."},
                {"Custom", "Caractères perso :"},
                {"AutoClear", "Vider le presse-papiers après 30 secondes"},
                {"Regenerate", "Régénérer"},
                {"Copy", "Copier"},
                {"GenCopy", "Générer && copier"},
                {"NoGroup", "Veuillez sélectionner au moins un jeu de caractères."},
                {"Strength", "Robustesse : {0}  ·  env. {1:0} bits d'entropie  ·  {2} caractères possibles"},
                {"Weak", "Faible"}, {"Medium", "Moyenne"}, {"Good", "Bonne"}, {"Strong", "Forte"}, {"VeryStrong", "Très forte"},
                {"Copied", "✔ Copié dans le presse-papiers"},
                {"CopiedClear", " (vidé dans 30 s)"},
                {"CopyFailed", "Échec de la copie : "},
                {"Cleared", "Presse-papiers vidé"},
            }),
            new Language("es", "Español", new Dictionary<string, string>
            {
                {"Title", "PWGen – Generador de contraseñas"},
                {"Length", "Longitud"},
                {"Chars", "Caracteres"},
                {"Upper", "Mayúsculas (A-Z)"},
                {"Lower", "Minúsculas (a-z)"},
                {"Digits", "Dígitos (0-9)"},
                {"Symbols", "Símbolos"},
                {"Ambiguous", "Excluir caracteres confusos (0 O 1 l I …)"},
                {"Layout", "Solo caracteres iguales en teclado alemán y EE. UU."},
                {"LayoutTip", "Solo permite caracteres que están en la misma tecla en los teclados\nalemán (QWERTZ) y estadounidense (QWERTY): a-x, A-X (sin Y/Z), 0-9 y {0}\nAsí la contraseña funciona aunque la distribución del teclado sea\nincorrecta (BIOS, consola, RDP, primer inicio de sesión …)."},
                {"Custom", "Caracteres propios:"},
                {"AutoClear", "Vaciar el portapapeles tras 30 segundos"},
                {"Regenerate", "Regenerar"},
                {"Copy", "Copiar"},
                {"GenCopy", "Generar && copiar"},
                {"NoGroup", "Seleccione al menos un conjunto de caracteres."},
                {"Strength", "Seguridad: {0}  ·  aprox. {1:0} bits de entropía  ·  {2} caracteres posibles"},
                {"Weak", "Débil"}, {"Medium", "Media"}, {"Good", "Buena"}, {"Strong", "Fuerte"}, {"VeryStrong", "Muy fuerte"},
                {"Copied", "✔ Copiado al portapapeles"},
                {"CopiedClear", " (se vaciará en 30 s)"},
                {"CopyFailed", "Error al copiar: "},
                {"Cleared", "Portapapeles vaciado"},
            }),
            new Language("zh", "中文 (简体)", new Dictionary<string, string>
            {
                {"Title", "PWGen – 密码生成器"},
                {"Length", "长度"},
                {"Chars", "字符"},
                {"Upper", "大写字母 (A-Z)"},
                {"Lower", "小写字母 (a-z)"},
                {"Digits", "数字 (0-9)"},
                {"Symbols", "特殊字符"},
                {"Ambiguous", "排除易混淆的字符 (0 O 1 l I …)"},
                {"Layout", "仅使用德语和美式键盘上相同的字符"},
                {"LayoutTip", "只允许在德语 (QWERTZ) 和美式 (QWERTY) 键盘上位于同一按键的字符：\na-x、A-X（不含 Y/Z）、0-9 以及 {0}\n这样即使键盘布局设置错误（BIOS、控制台、RDP、首次登录等），\n密码也能正确输入。"},
                {"Custom", "自定义字符："},
                {"AutoClear", "30 秒后清空剪贴板"},
                {"Regenerate", "重新生成"},
                {"Copy", "复制"},
                {"GenCopy", "生成并复制"},
                {"NoGroup", "请至少选择一种字符类型。"},
                {"Strength", "强度：{0}  ·  约 {1:0} 位熵  ·  {2} 个可用字符"},
                {"Weak", "弱"}, {"Medium", "中等"}, {"Good", "良好"}, {"Strong", "强"}, {"VeryStrong", "非常强"},
                {"Copied", "✔ 已复制到剪贴板"},
                {"CopiedClear", "（30 秒后清空）"},
                {"CopyFailed", "复制失败："},
                {"Cleared", "剪贴板已清空"},
            }),
            new Language("ja", "日本語", new Dictionary<string, string>
            {
                {"Title", "PWGen – パスワード生成ツール"},
                {"Length", "長さ"},
                {"Chars", "文字"},
                {"Upper", "大文字 (A-Z)"},
                {"Lower", "小文字 (a-z)"},
                {"Digits", "数字 (0-9)"},
                {"Symbols", "記号"},
                {"Ambiguous", "紛らわしい文字を除外 (0 O 1 l I …)"},
                {"Layout", "ドイツ語と英語 (US) キーボードで同じ文字のみ"},
                {"LayoutTip", "ドイツ語 (QWERTZ) と英語 (US, QWERTY) キーボードで同じキーにある文字のみを使用します：\na-x、A-X（Y/Z を除く）、0-9、{0}\nキーボード配列の設定が違っていても（BIOS、コンソール、RDP、初回ログオンなど）\n正しく入力できます。"},
                {"Custom", "カスタム文字："},
                {"AutoClear", "30 秒後にクリップボードを消去"},
                {"Regenerate", "再生成"},
                {"Copy", "コピー"},
                {"GenCopy", "生成してコピー"},
                {"NoGroup", "文字の種類を 1 つ以上選択してください。"},
                {"Strength", "強度：{0}  ·  約 {1:0} ビットのエントロピー  ·  使用可能な文字 {2} 種類"},
                {"Weak", "弱い"}, {"Medium", "普通"}, {"Good", "良い"}, {"Strong", "強い"}, {"VeryStrong", "非常に強い"},
                {"Copied", "✔ クリップボードにコピーしました"},
                {"CopiedClear", "（30 秒後に消去）"},
                {"CopyFailed", "コピーに失敗しました："},
                {"Cleared", "クリップボードを消去しました"},
            }),
        };

        // Design-Auswahl: System / Hell / Dunkel
        public static readonly Dictionary<string, string[]> ThemeNames = new Dictionary<string, string[]>
        {
            {"en", new[] {"System", "Light", "Dark"}},
            {"de", new[] {"System", "Hell", "Dunkel"}},
            {"fr", new[] {"Système", "Clair", "Sombre"}},
            {"es", new[] {"Sistema", "Claro", "Oscuro"}},
            {"zh", new[] {"跟随系统", "浅色", "深色"}},
            {"ja", new[] {"システム", "ライト", "ダーク"}},
        };

        public static Language Current = All[0];

        public static string T(string key)
        {
            string s;
            if (Current.Text.TryGetValue(key, out s)) return s;
            if (All[0].Text.TryGetValue(key, out s)) return s;
            return key;
        }

        public static Language Find(string code)
        {
            foreach (var l in All) if (string.Equals(l.Code, code, StringComparison.OrdinalIgnoreCase)) return l;
            return null;
        }

        // Systemsprache, falls unterstützt, sonst Englisch
        public static Language Default()
        {
            return Find(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName) ?? All[0];
        }
    }

    // --- Farben für helles und dunkles Design ------------------------------------
    class Palette
    {
        public bool Dark;
        public Color Back, Input, Text, SubText, Border, Button, ButtonBorder, Accent;
        public Color Weak, Medium, Good, Strong, VeryStrong, Ok, Error, Dim;

        public static readonly Palette Light = new Palette
        {
            Dark = false,
            Back = SystemColors.Control, Input = Color.White, Text = SystemColors.ControlText,
            SubText = Color.Gray, Border = Color.FromArgb(200, 200, 200),
            Button = SystemColors.Control, ButtonBorder = Color.FromArgb(173, 173, 173),
            Accent = Color.FromArgb(79, 70, 229),
            Weak = Color.Firebrick, Medium = Color.DarkOrange, Good = Color.OliveDrab,
            Strong = Color.SeaGreen, VeryStrong = Color.DarkGreen,
            Ok = Color.SeaGreen, Error = Color.Firebrick, Dim = Color.DimGray,
        };

        public static readonly Palette DarkTheme = new Palette
        {
            Dark = true,
            Back = Color.FromArgb(32, 32, 36), Input = Color.FromArgb(45, 45, 50), Text = Color.FromArgb(235, 235, 240),
            SubText = Color.FromArgb(150, 150, 160), Border = Color.FromArgb(70, 70, 78),
            Button = Color.FromArgb(52, 52, 58), ButtonBorder = Color.FromArgb(85, 85, 95),
            Accent = Color.FromArgb(99, 90, 245),
            Weak = Color.FromArgb(255, 107, 107), Medium = Color.FromArgb(255, 169, 77), Good = Color.FromArgb(192, 235, 117),
            Strong = Color.FromArgb(105, 219, 124), VeryStrong = Color.FromArgb(81, 207, 102),
            Ok = Color.FromArgb(105, 219, 124), Error = Color.FromArgb(255, 107, 107), Dim = Color.FromArgb(170, 170, 180),
        };
    }

    // GroupBox mit dezentem Rahmen im dunklen Design (Standard zeichnet ihn grell weiß)
    class ThemedGroupBox : GroupBox
    {
        public Color BorderColor = Color.Empty;

        protected override void OnPaint(PaintEventArgs e)
        {
            if (BorderColor.IsEmpty) { base.OnPaint(e); return; }
            var g = e.Graphics;
            g.Clear(BackColor);
            Size ts = TextRenderer.MeasureText(g, Text, Font);
            int top = ts.Height / 2;
            using (var pen = new Pen(BorderColor))
                g.DrawRectangle(pen, 0, top, Width - 1, Height - top - 1);
            var textRect = new Rectangle(6, 0, ts.Width, ts.Height);
            using (var b = new SolidBrush(BackColor)) g.FillRectangle(b, textRect);
            TextRenderer.DrawText(g, Text, Font, textRect, ForeColor, TextFormatFlags.Left);
        }
    }

    // System-DLLs nur aus System32 laden (Schutz vor DLL-Planting neben der portablen EXE)
    static class NativeMethods
    {
        [DllImport("dwmapi.dll"), DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode), DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        public static extern int SetWindowTheme(IntPtr hwnd, string appName, string idList);
    }

    class MainForm : Form
    {
        TextBox txtPassword;
        NumericUpDown numLength;
        TrackBar trkLength;
        GroupBox grpLen, grpChars;
        CheckBox chkUpper, chkLower, chkDigits, chkSymbols, chkAmbiguous, chkLayout, chkCustom, chkAutoClear;
        TextBox txtCustom;
        Label lblStrength, lblStatus;
        ProgressBar barStrength;
        Button btnGenerate, btnCopy, btnGenCopy;
        ComboBox cmbLanguage, cmbTheme;
        Label lblCopy;
        ToolTip tips;
        string themeMode = "system";   // system | light | dark
        Palette pal = Palette.Light;
        static readonly string[] ThemeCodes = { "system", "light", "dark" };
        Timer clearTimer, statusTimer;
        string lastCopied;
        bool loading;

        const string IniName = "PWGen.ini";
        static readonly string ExeDir = Path.GetDirectoryName(Application.ExecutablePath);
        // INI neben der EXE: portable Einstellungen bzw. vom Admin verteilte Standardwerte
        static readonly string ExeIni = Path.Combine(ExeDir, IniName);
        static readonly string SettingsPath = IsInstalled()
            ? Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "PWGen"), IniName)
            : ExeIni;

        // Installiert (unter Program Files) -> Einstellungen pro Benutzer in %APPDATA%, sonst portabel
        static bool IsInstalled()
        {
            foreach (var f in new[] { Environment.SpecialFolder.ProgramFiles, Environment.SpecialFolder.ProgramFilesX86 })
            {
                string pf = Environment.GetFolderPath(f);
                if (pf.Length > 0 && ExeDir.StartsWith(pf.TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            string w6432 = Environment.GetEnvironmentVariable("ProgramW6432");
            return !string.IsNullOrEmpty(w6432) &&
                ExeDir.StartsWith(w6432.TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase);
        }

        public MainForm()
        {
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5f);
            ClientSize = new Size(480, 480);
            try
            {
                using (var s = typeof(MainForm).Assembly.GetManifestResourceStream("PWGen.ico"))
                    if (s != null) Icon = new Icon(s);
            }
            catch { }
            tips = new ToolTip { AutoPopDelay = 20000 };

            // Passwortfeld
            txtPassword = new TextBox
            {
                Location = new Point(16, 16), Width = 448, ReadOnly = true,
                Font = new Font("Consolas", 14f), BackColor = Color.White,
                TextAlign = HorizontalAlignment.Center
            };
            Controls.Add(txtPassword);

            barStrength = new ProgressBar { Location = new Point(16, 54), Size = new Size(448, 8), Maximum = 100 };
            Controls.Add(barStrength);
            lblStrength = new Label { Location = new Point(16, 66), AutoSize = true, ForeColor = Color.DimGray };
            Controls.Add(lblStrength);

            // Länge
            grpLen = new ThemedGroupBox { Location = new Point(16, 92), Size = new Size(448, 70) };
            trkLength = new TrackBar
            {
                Location = new Point(10, 22), Width = 350, Minimum = 4, Maximum = 128,
                TickFrequency = 8, Value = 20, SmallChange = 1, LargeChange = 4
            };
            numLength = new NumericUpDown
            {
                Location = new Point(370, 26), Width = 66, Minimum = 4, Maximum = 128, Value = 20
            };
            trkLength.ValueChanged += delegate { if (numLength.Value != trkLength.Value) numLength.Value = trkLength.Value; };
            numLength.ValueChanged += delegate
            {
                if (trkLength.Value != (int)numLength.Value) trkLength.Value = (int)numLength.Value;
                OnOptionsChanged();
            };
            grpLen.Controls.Add(trkLength);
            grpLen.Controls.Add(numLength);
            Controls.Add(grpLen);

            // Zeichen
            grpChars = new ThemedGroupBox { Location = new Point(16, 170), Size = new Size(448, 176) };
            chkUpper = MakeCheck(10, 24, true);
            chkLower = MakeCheck(230, 24, true);
            chkDigits = MakeCheck(10, 50, true);
            chkSymbols = MakeCheck(230, 50, true);
            chkAmbiguous = MakeCheck(10, 76, false);
            chkLayout = MakeCheck(10, 102, true);
            chkLayout.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            chkCustom = MakeCheck(10, 136, false);
            txtCustom = new TextBox { Location = new Point(145, 134), Width = 290, Font = new Font("Consolas", 10f) };
            txtCustom.TextChanged += delegate { if (!loading && txtCustom.Text.Length > 0) chkCustom.Checked = true; OnOptionsChanged(); };
            foreach (var c in new Control[] { chkUpper, chkLower, chkDigits, chkSymbols, chkAmbiguous, chkLayout, chkCustom, txtCustom })
                grpChars.Controls.Add(c);
            Controls.Add(grpChars);

            chkAutoClear = new CheckBox { Location = new Point(18, 354), AutoSize = true, Checked = true };
            chkAutoClear.CheckedChanged += delegate { SaveSettings(); };
            Controls.Add(chkAutoClear);

            // Buttons
            btnGenerate = new Button { Location = new Point(16, 388), Size = new Size(130, 38) };
            btnCopy = new Button { Location = new Point(154, 388), Size = new Size(100, 38) };
            btnGenCopy = new Button
            {
                Location = new Point(262, 388), Size = new Size(202, 38),
                BackColor = Color.FromArgb(79, 70, 229), ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            btnGenCopy.FlatAppearance.BorderSize = 0;
            btnGenerate.Click += delegate { GeneratePassword(); };
            btnCopy.Click += delegate { CopyPassword(); };
            btnGenCopy.Click += delegate { if (GeneratePassword()) CopyPassword(); };
            Controls.Add(btnGenerate); Controls.Add(btnCopy); Controls.Add(btnGenCopy);
            AcceptButton = btnGenCopy;

            lblStatus = new Label { Location = new Point(16, 430), Size = new Size(448, 20), ForeColor = Color.SeaGreen };
            Controls.Add(lblStatus);

            // Fußzeile: Sprache + Copyright
            cmbLanguage = new ComboBox { Location = new Point(16, 450), Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var l in Strings.All) cmbLanguage.Items.Add(l);
            cmbLanguage.SelectedIndexChanged += delegate
            {
                var l = cmbLanguage.SelectedItem as Language;
                if (l == null || l == Strings.Current) return;
                Strings.Current = l;
                ApplyLanguage();
                SaveSettings();
            };
            Controls.Add(cmbLanguage);

            cmbTheme = new ComboBox { Location = new Point(152, 450), Width = 100, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTheme.SelectedIndexChanged += delegate
            {
                if (loading || cmbTheme.SelectedIndex < 0) return;
                themeMode = ThemeCodes[cmbTheme.SelectedIndex];
                ApplyTheme();
                SaveSettings();
            };
            Controls.Add(cmbTheme);

            var ver = typeof(MainForm).Assembly.GetName().Version;
            lblCopy = new Label
            {
                Text = string.Format("PWGen {0}.{1}.{2}  ·  © 2026 René Leitner", ver.Major, ver.Minor, ver.Build),
                Location = new Point(256, 450), Size = new Size(208, 24), TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 8f)
            };
            tips.SetToolTip(lblCopy, "Copyright © 2026 René Leitner");
            Controls.Add(lblCopy);

            // Systemdesign beobachten (wirkt nur im Modus "System")
            UserPreferenceChangedEventHandler onPref = (s, e) =>
            {
                if (e.Category == UserPreferenceCategory.General && themeMode == "system")
                    BeginInvoke(new Action(ApplyTheme));
            };
            SystemEvents.UserPreferenceChanged += onPref;
            FormClosed += delegate { SystemEvents.UserPreferenceChanged -= onPref; };

            clearTimer = new Timer { Interval = 30000 };
            clearTimer.Tick += delegate { ClearClipboardIfOurs(); };
            statusTimer = new Timer { Interval = 3000 };
            statusTimer.Tick += delegate { statusTimer.Stop(); lblStatus.Text = ""; };

            KeyPreview = true;
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.F5) { GeneratePassword(); e.Handled = true; }
                else if (e.Control && e.KeyCode == Keys.C && !txtCustom.Focused) { CopyPassword(); e.Handled = true; }
            };
            FormClosing += delegate { if (clearTimer.Enabled) ClearClipboardIfOurs(); SaveSettings(); };

            Strings.Current = Strings.Default();
            LoadSettings();
            loading = true;
            cmbLanguage.SelectedItem = Strings.Current;
            loading = false;
            ApplyLanguage();
            ApplyTheme();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            SetDarkTitleBar(pal.Dark);
        }

        // --- Design -------------------------------------------------------------------
        static bool SystemUsesDarkTheme()
        {
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    object v = k == null ? null : k.GetValue("AppsUseLightTheme");
                    return v is int && (int)v == 0;
                }
            }
            catch { return false; }
        }

        void SetDarkTitleBar(bool dark)
        {
            if (!IsHandleCreated) return;
            int v = dark ? 1 : 0;
            // 20 = DWMWA_USE_IMMERSIVE_DARK_MODE (Windows 10 20H1+ / 11), 19 = ältere Windows-10-Builds
            if (NativeMethods.DwmSetWindowAttribute(Handle, 20, ref v, 4) != 0)
                NativeMethods.DwmSetWindowAttribute(Handle, 19, ref v, 4);
        }

        void ApplyTheme()
        {
            bool dark = themeMode == "dark" || (themeMode == "system" && SystemUsesDarkTheme());
            pal = dark ? Palette.DarkTheme : Palette.Light;
            SuspendLayout();
            BackColor = pal.Back;
            ForeColor = pal.Text;
            StyleTree(this);
            // Hauptbutton behält die Akzentfarbe
            btnGenCopy.FlatStyle = FlatStyle.Flat;
            btnGenCopy.BackColor = pal.Accent;
            btnGenCopy.ForeColor = Color.White;
            btnGenCopy.FlatAppearance.BorderSize = 0;
            lblCopy.ForeColor = pal.SubText;
            ResumeLayout(true);
            SetDarkTitleBar(dark);
            GeneratePassword();   // Stärkefarben neu setzen
            Invalidate(true);
        }

        void StyleTree(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox || c is NumericUpDown)
                {
                    c.BackColor = pal.Input;
                    c.ForeColor = pal.Text;
                    if (c is TextBox) ((TextBox)c).BorderStyle = pal.Dark ? BorderStyle.FixedSingle : BorderStyle.Fixed3D;
                    if (c is NumericUpDown)
                    {
                        ((NumericUpDown)c).BorderStyle = pal.Dark ? BorderStyle.FixedSingle : BorderStyle.Fixed3D;
                        // Pfeiltasten dunkel zeichnen
                        foreach (Control child in c.Controls)
                            if (!(child is TextBox))
                            {
                                NativeMethods.SetWindowTheme(child.Handle, pal.Dark ? "DarkMode_Explorer" : null, null);
                                child.Invalidate();
                            }
                    }
                }
                else if (c is ComboBox)
                {
                    var cb = (ComboBox)c;
                    // "DarkMode_CFD" = dunkle Combobox von Windows (inkl. Pfeil und Liste)
                    cb.FlatStyle = FlatStyle.Standard;
                    NativeMethods.SetWindowTheme(cb.Handle, pal.Dark ? "DarkMode_CFD" : null, null);
                    cb.BackColor = pal.Dark ? pal.Input : SystemColors.Window;
                    cb.ForeColor = pal.Text;
                }
                else if (c is Button && c != btnGenCopy)
                {
                    var b = (Button)c;
                    if (pal.Dark)
                    {
                        b.FlatStyle = FlatStyle.Flat;
                        b.BackColor = pal.Button;
                        b.ForeColor = pal.Text;
                        b.FlatAppearance.BorderColor = pal.ButtonBorder;
                        b.FlatAppearance.BorderSize = 1;
                    }
                    else
                    {
                        b.FlatStyle = FlatStyle.Standard;
                        b.BackColor = SystemColors.Control;
                        b.ForeColor = SystemColors.ControlText;
                        b.UseVisualStyleBackColor = true;
                    }
                }
                else if (c is GroupBox || c is CheckBox || c is TrackBar)
                {
                    c.BackColor = pal.Back;
                    c.ForeColor = pal.Text;
                    // Häkchen-Kästchen, Regler & Co. im dunklen Windows-Stil zeichnen
                    NativeMethods.SetWindowTheme(c.Handle, pal.Dark ? "DarkMode_Explorer" : null, null);
                    if (c is ThemedGroupBox) ((ThemedGroupBox)c).BorderColor = pal.Dark ? pal.Border : Color.Empty;
                }
                if (c.HasChildren) StyleTree(c);
            }
        }

        CheckBox MakeCheck(int x, int y, bool isChecked)
        {
            var c = new CheckBox { Location = new Point(x, y), AutoSize = true, Checked = isChecked };
            c.CheckedChanged += delegate { OnOptionsChanged(); };
            return c;
        }

        static string T(string key) { return Strings.T(key); }

        // Alle Texte in der aktuellen Sprache setzen
        void ApplyLanguage()
        {
            SuspendLayout();
            Text = T("Title");
            grpLen.Text = T("Length");
            grpChars.Text = T("Chars");
            chkUpper.Text = T("Upper");
            chkLower.Text = T("Lower");
            chkDigits.Text = T("Digits");
            chkSymbols.Text = T("Symbols") + " (" + Generator.Symbols.Substring(0, 6) + "…)";
            chkSymbols.UseMnemonic = false;
            chkAmbiguous.Text = T("Ambiguous");
            chkLayout.Text = T("Layout");
            tips.SetToolTip(chkLayout, string.Format(T("LayoutTip"), Generator.LayoutSafeSymbols));
            chkCustom.Text = T("Custom");
            chkAutoClear.Text = T("AutoClear");
            btnGenerate.Text = T("Regenerate");
            btnCopy.Text = T("Copy");
            btnGenCopy.Text = T("GenCopy");
            // Design-Auswahl übersetzen, Auswahl beibehalten
            bool wasLoading = loading;
            loading = true;
            cmbTheme.Items.Clear();
            string[] names;
            if (!Strings.ThemeNames.TryGetValue(Strings.Current.Code, out names)) names = Strings.ThemeNames["en"];
            cmbTheme.Items.AddRange(names);
            cmbTheme.SelectedIndex = Math.Max(0, Array.IndexOf(ThemeCodes, themeMode));
            loading = wasLoading;
            // Eingabefeld rechts neben "Eigene Zeichen" ausrichten
            int left = Math.Max(120, chkCustom.Right + 6);
            txtCustom.Left = left;
            txtCustom.Width = 438 - left;
            ResumeLayout(true);
            lblStatus.Text = "";
            GeneratePassword();
        }

        void OnOptionsChanged()
        {
            if (loading) return;
            GeneratePassword();
            SaveSettings();
        }

        List<string> GetGroups()
        {
            bool ex = chkAmbiguous.Checked, ls = chkLayout.Checked;
            var groups = new List<string>();
            if (chkUpper.Checked) groups.Add(Generator.Filter(Generator.Upper, ex, ls));
            if (chkLower.Checked) groups.Add(Generator.Filter(Generator.Lower, ex, ls));
            if (chkDigits.Checked) groups.Add(Generator.Filter(Generator.Digits, ex, ls));
            if (chkSymbols.Checked) groups.Add(Generator.Filter(Generator.Symbols, ex, ls));
            if (chkCustom.Checked) groups.Add(Generator.Filter(txtCustom.Text, ex, ls));
            groups.RemoveAll(g => g.Length == 0);
            return groups;
        }

        bool GeneratePassword()
        {
            var groups = GetGroups();
            if (groups.Count == 0)
            {
                txtPassword.Text = "";
                barStrength.Value = 0;
                lblStrength.Text = T("NoGroup");
                lblStrength.ForeColor = pal.Error;
                return false;
            }
            int len = (int)numLength.Value;
            txtPassword.Text = Generator.Generate(len, groups);
            UpdateStrength(len, groups);
            return true;
        }

        void UpdateStrength(int len, List<string> groups)
        {
            var sb = new StringBuilder();
            foreach (var g in groups) sb.Append(g);
            int poolSize = Generator.Filter(sb.ToString(), false).Length;
            double bits = len * Math.Log(poolSize, 2);
            string rating; Color col;
            if (bits < 40) { rating = T("Weak"); col = pal.Weak; }
            else if (bits < 60) { rating = T("Medium"); col = pal.Medium; }
            else if (bits < 80) { rating = T("Good"); col = pal.Good; }
            else if (bits < 128) { rating = T("Strong"); col = pal.Strong; }
            else { rating = T("VeryStrong"); col = pal.VeryStrong; }
            barStrength.Value = (int)Math.Min(100, bits / 128.0 * 100);
            lblStrength.ForeColor = col;
            lblStrength.Text = string.Format(T("Strength"), rating, bits, poolSize);
        }

        void CopyPassword()
        {
            if (txtPassword.Text.Length == 0) return;
            try
            {
                // Nicht in den Zwischenablageverlauf (Win+V) und nicht in die Cloud-Synchronisierung
                var data = new DataObject();
                data.SetData(DataFormats.UnicodeText, txtPassword.Text);
                data.SetData("ExcludeClipboardContentFromMonitorProcessing", new MemoryStream(new byte[4]));
                data.SetData("CanIncludeInClipboardHistory", new MemoryStream(new byte[4]));
                data.SetData("CanUploadToCloudClipboard", new MemoryStream(new byte[4]));
                Clipboard.SetDataObject(data, true);
                lastCopied = txtPassword.Text;
                string msg = T("Copied");
                if (chkAutoClear.Checked)
                {
                    clearTimer.Stop(); clearTimer.Start();
                    msg += T("CopiedClear");
                }
                ShowStatus(msg, pal.Ok);
            }
            catch (Exception ex)
            {
                ShowStatus(T("CopyFailed") + ex.Message, pal.Error);
            }
        }

        void ClearClipboardIfOurs()
        {
            clearTimer.Stop();
            try
            {
                if (lastCopied != null && Clipboard.ContainsText() && Clipboard.GetText() == lastCopied)
                {
                    Clipboard.Clear();
                    ShowStatus(T("Cleared"), pal.Dim);
                }
            }
            catch { }
            lastCopied = null;
        }

        void ShowStatus(string text, Color color)
        {
            lblStatus.ForeColor = color;
            lblStatus.Text = text;
            statusTimer.Stop(); statusTimer.Start();
        }

        // --- Einstellungen: INI neben der EXE (portabel) bzw. in %APPDATA%\PWGen (installiert) ---
        void LoadSettings()
        {
            loading = true;
            try
            {
                string path = File.Exists(SettingsPath) ? SettingsPath : ExeIni;
                if (!File.Exists(path)) return;
                foreach (var line in File.ReadAllLines(path, Encoding.UTF8))
                {
                    int i = line.IndexOf('=');
                    if (i < 0) continue;
                    string k = line.Substring(0, i), v = line.Substring(i + 1);
                    switch (k)
                    {
                        case "Language": var l = Strings.Find(v); if (l != null) Strings.Current = l; break;
                        case "Theme": if (Array.IndexOf(ThemeCodes, v) >= 0) themeMode = v; break;
                        case "Length": int n; if (int.TryParse(v, out n)) numLength.Value = Math.Max(4, Math.Min(128, n)); break;
                        case "Upper": chkUpper.Checked = v == "1"; break;
                        case "Lower": chkLower.Checked = v == "1"; break;
                        case "Digits": chkDigits.Checked = v == "1"; break;
                        case "Symbols": chkSymbols.Checked = v == "1"; break;
                        case "ExcludeAmbiguous": chkAmbiguous.Checked = v == "1"; break;
                        case "LayoutSafe": chkLayout.Checked = v == "1"; break;
                        case "UseCustom": chkCustom.Checked = v == "1"; break;
                        case "Custom": txtCustom.Text = v; break;
                        case "AutoClear": chkAutoClear.Checked = v == "1"; break;
                    }
                }
            }
            catch { }
            finally { loading = false; }
        }

        void SaveSettings()
        {
            if (loading) return;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath));
                File.WriteAllLines(SettingsPath, new[]
                {
                    "Language=" + Strings.Current.Code,
                    "Theme=" + themeMode,
                    "Length=" + numLength.Value,
                    "Upper=" + B(chkUpper), "Lower=" + B(chkLower), "Digits=" + B(chkDigits),
                    "Symbols=" + B(chkSymbols), "ExcludeAmbiguous=" + B(chkAmbiguous), "LayoutSafe=" + B(chkLayout),
                    "UseCustom=" + B(chkCustom), "Custom=" + txtCustom.Text,
                    "AutoClear=" + B(chkAutoClear)
                }, Encoding.UTF8);
            }
            catch { } // z. B. schreibgeschützter USB-Stick: einfach ohne Speichern weiter
        }

        static string B(CheckBox c) { return c.Checked ? "1" : "0"; }
    }
}
