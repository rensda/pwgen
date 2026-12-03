// PWGen – Passwort-Generator (WinForms, .NET Framework 4.x)
// Copyright © 2026 René Leitner
// SPDX-License-Identifier: Apache-2.0 OR MIT
// Kompilieren: siehe build.ps1
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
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
[assembly: System.Reflection.AssemblyVersion("1.5.0.0")]
[assembly: System.Reflection.AssemblyFileVersion("1.5.0.0")]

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

    // --- Farben für helles und dunkles Design (Windows-11-Stil: graue Fläche, weiße Karten) ---
    class Palette
    {
        public bool Dark;
        public Color Back, Card, Input, Text, SubText, Border, Accent;
        public Color Weak, Medium, Good, Strong, VeryStrong, Ok, Error, Dim;

        public static readonly Palette Light = new Palette
        {
            Dark = false,
            Back = Color.FromArgb(243, 243, 246), Card = Color.White, Input = Color.FromArgb(251, 251, 252),
            Text = Color.FromArgb(26, 26, 30), SubText = Color.FromArgb(96, 96, 104), Border = Color.FromArgb(222, 222, 228),
            Accent = Color.FromArgb(79, 70, 229),
            Weak = Color.FromArgb(196, 43, 28), Medium = Color.FromArgb(196, 98, 0), Good = Color.FromArgb(120, 140, 20),
            Strong = Color.FromArgb(16, 124, 16), VeryStrong = Color.FromArgb(0, 100, 60),
            Ok = Color.FromArgb(16, 124, 16), Error = Color.FromArgb(196, 43, 28), Dim = Color.FromArgb(96, 96, 104),
        };

        public static readonly Palette DarkTheme = new Palette
        {
            Dark = true,
            Back = Color.FromArgb(32, 32, 34), Card = Color.FromArgb(43, 43, 46), Input = Color.FromArgb(52, 52, 56),
            Text = Color.FromArgb(245, 245, 247), SubText = Color.FromArgb(160, 160, 168), Border = Color.FromArgb(64, 64, 70),
            Accent = Color.FromArgb(110, 102, 255),
            Weak = Color.FromArgb(255, 153, 164), Medium = Color.FromArgb(252, 185, 0), Good = Color.FromArgb(192, 235, 117),
            Strong = Color.FromArgb(108, 203, 95), VeryStrong = Color.FromArgb(81, 207, 102),
            Ok = Color.FromArgb(108, 203, 95), Error = Color.FromArgb(255, 153, 164), Dim = Color.FromArgb(160, 160, 168),
        };
    }

    // System-DLLs nur aus System32 laden (Schutz vor DLL-Planting neben der portablen EXE)
    static class NativeMethods
    {
        [DllImport("dwmapi.dll"), DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);
    }

    // --- Eigene Bedienelemente im Windows-11-Stil (abgerundet, ohne 3D-Rahmen) ------------
    static class Ui
    {
        static string family;

        // Windows 11 bringt "Segoe UI Variable" mit, Windows 10 nur "Segoe UI"
        public static Font Font(float size, FontStyle style = FontStyle.Regular)
        {
            if (family == null)
                using (var f = new Font("Segoe UI Variable Text", 10f))
                    family = f.Name == "Segoe UI Variable Text" ? f.Name : "Segoe UI";
            return new Font(family, size, style);
        }

        public static GraphicsPath Round(RectangleF r, float radius)
        {
            var p = new GraphicsPath();
            float d = Math.Min(2 * radius, Math.Min(r.Width, r.Height));
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static Color Mix(Color a, Color b, float t)
        {
            return Color.FromArgb((int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
        }

        public static Color Bg(Control c, Palette p) { return c.Parent != null ? c.Parent.BackColor : p.Back; }
    }

    // Weiße Karte mit abgerundeten Ecken (wie in den Windows-11-Einstellungen)
    class CardPanel : Panel
    {
        Palette pal = Palette.Light;

        public CardPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint, true);
        }

        public void SetPalette(Palette p) { pal = p; BackColor = p.Card; Invalidate(true); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Ui.Bg(this, pal));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var p = Ui.Round(new RectangleF(0.5f, 0.5f, Width - 1, Height - 1), 8))
            {
                using (var b = new SolidBrush(pal.Card)) g.FillPath(b, p);
                using (var pen = new Pen(pal.Border)) g.DrawPath(pen, p);
            }
        }
    }

    abstract class FluentControl : Control
    {
        protected Palette Pal = Palette.Light;
        protected bool Hover, Pressed;

        protected FluentControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint | ControlStyles.Selectable | ControlStyles.StandardClick, true);
            TabStop = true;
            Cursor = Cursors.Hand;
        }

        public void SetPalette(Palette p) { Pal = p; Invalidate(); }

        protected override void OnMouseEnter(EventArgs e) { Hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { Hover = Pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { Pressed = true; Focus(); Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { Pressed = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnTextChanged(EventArgs e) { AccessibleName = Text; Invalidate(); base.OnTextChanged(e); }

        protected Color Bg { get { return Ui.Bg(this, Pal); } }

        protected Graphics Begin(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Bg);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            return g;
        }

        // Tastatur-Fokus sichtbar machen (nur bei Bedienung per Tastatur)
        protected void FocusRing(Graphics g, RectangleF r, float radius)
        {
            if (!Focused || !ShowFocusCues) return;
            using (var p = Ui.Round(r, radius))
            using (var pen = new Pen(Pal.Text, 2f))
                g.DrawPath(pen, p);
        }
    }

    // Schaltfläche: Akzent (gefüllt) oder normal (mit Rahmen)
    class FluentButton : FluentControl
    {
        public bool Accent;

        public FluentButton() { AccessibleRole = AccessibleRole.PushButton; }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter) { OnClick(EventArgs.Empty); e.Handled = true; }
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = Begin(e);
            var r = new RectangleF(1, 1, Width - 2, Height - 2);
            Color fill, text, border;
            if (Accent)
            {
                fill = !Enabled ? Ui.Mix(Pal.Accent, Bg, 0.55f)
                     : Pressed ? Ui.Mix(Pal.Accent, Color.Black, 0.15f)
                     : Hover ? Ui.Mix(Pal.Accent, Color.White, 0.12f) : Pal.Accent;
                text = Color.White;
                border = fill;
            }
            else
            {
                fill = Pressed ? Ui.Mix(Pal.Card, Pal.Text, 0.08f) : Hover && Enabled ? Ui.Mix(Pal.Card, Pal.Text, 0.04f) : Pal.Card;
                text = Enabled ? Pal.Text : Pal.SubText;
                border = Pal.Border;
            }
            using (var p = Ui.Round(r, 6))
            {
                using (var b = new SolidBrush(fill)) g.FillPath(b, p);
                using (var pen = new Pen(border)) g.DrawPath(pen, p);
            }
            TextRenderer.DrawText(g, Text, Font, Rectangle.Round(r), text, fill,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            FocusRing(g, new RectangleF(0.5f, 0.5f, Width - 1, Height - 1), 7);
        }
    }

    // Ein/Aus-Schalter mit Beschriftung (statt Kontrollkästchen)
    class ToggleSwitch : FluentControl
    {
        bool on;
        public event EventHandler CheckedChanged;

        public ToggleSwitch() { AccessibleRole = AccessibleRole.CheckButton; }

        public bool Checked
        {
            get { return on; }
            set
            {
                if (on == value) return;
                on = value;
                AccessibleDescription = on ? "On" : "Off";
                Invalidate();
                if (CheckedChanged != null) CheckedChanged(this, EventArgs.Empty);
            }
        }

        protected override void OnClick(EventArgs e) { if (Enabled) Checked = !Checked; base.OnClick(e); }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space) { Checked = !Checked; e.Handled = true; }
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = Begin(e);
            const float tw = 40, th = 20;
            float ty = (Height - th) / 2f;
            var track = new RectangleF(1, ty, tw, th);
            Color fill = on ? Pal.Accent : Pal.Input;
            if (!Enabled) fill = Ui.Mix(fill, Bg, 0.5f);
            using (var p = Ui.Round(track, th / 2))
            {
                using (var b = new SolidBrush(fill)) g.FillPath(b, p);
                if (!on) using (var pen = new Pen(Enabled ? Pal.SubText : Pal.Border)) g.DrawPath(pen, p);
            }
            float k = Hover && Enabled ? 14 : 12;
            float kx = on ? track.Right - (Hover ? 3 : 4) - k : track.X + (Hover ? 3 : 4), ky = ty + (th - k) / 2f;
            using (var b = new SolidBrush(on ? Color.White : (Enabled ? Pal.SubText : Pal.Border))) g.FillEllipse(b, kx, ky, k, k);
            TextRenderer.DrawText(g, Text, Font, new Rectangle((int)tw + 12, 0, Width - (int)tw - 12, Height),
                Enabled ? Pal.Text : Pal.SubText, Bg, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            FocusRing(g, new RectangleF(0.5f, ty - 2.5f, tw + 1, th + 5), th / 2 + 2);
        }
    }

    // Auswahl aus wenigen Möglichkeiten nebeneinander (statt Klappliste)
    class Segmented : FluentControl
    {
        string[] items = new string[0];
        int index = -1, hoverIndex = -1;
        public event EventHandler SelectedIndexChanged;

        public Segmented() { AccessibleRole = AccessibleRole.PageTabList; }

        public string[] Items { get { return items; } set { items = value ?? new string[0]; Invalidate(); } }

        public int SelectedIndex
        {
            get { return index; }
            set
            {
                if (index == value) return;
                index = value;
                AccessibleDescription = index >= 0 && index < items.Length ? items[index] : "";
                Invalidate();
                if (SelectedIndexChanged != null) SelectedIndexChanged(this, EventArgs.Empty);
            }
        }

        int At(int x) { return items.Length == 0 ? -1 : Math.Max(0, Math.Min(items.Length - 1, x * items.Length / Math.Max(1, Width))); }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int h = At(e.X);
            if (h != hoverIndex) { hoverIndex = h; Invalidate(); }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e) { hoverIndex = -1; base.OnMouseLeave(e); }
        protected override void OnMouseClick(MouseEventArgs e) { if (Enabled) SelectedIndex = At(e.X); base.OnMouseClick(e); }
        protected override bool IsInputKey(Keys k) { return k == Keys.Left || k == Keys.Right || base.IsInputKey(k); }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left && index > 0) SelectedIndex = index - 1;
            else if (e.KeyCode == Keys.Right && index < items.Length - 1) SelectedIndex = index + 1;
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = Begin(e);
            var r = new RectangleF(1, 1, Width - 2, Height - 2);
            using (var p = Ui.Round(r, 7))
            {
                using (var b = new SolidBrush(Pal.Card)) g.FillPath(b, p);
                using (var pen = new Pen(Pal.Border)) g.DrawPath(pen, p);
            }
            float w = r.Width / Math.Max(1, items.Length);
            for (int i = 0; i < items.Length; i++)
            {
                var seg = new RectangleF(r.X + i * w + 3, r.Y + 3, w - 6, r.Height - 6);
                bool sel = i == index;
                if (sel || i == hoverIndex)
                    using (var p = Ui.Round(seg, 5))
                    using (var b = new SolidBrush(sel ? Pal.Accent : Ui.Mix(Pal.Card, Pal.Text, 0.07f)))
                        g.FillPath(b, p);
                TextRenderer.DrawText(g, items[i], Font, Rectangle.Round(seg), sel ? Color.White : Pal.Text, Color.Transparent,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
            FocusRing(g, new RectangleF(0.5f, 0.5f, Width - 1, Height - 1), 8);
        }
    }

    // Klappmenü für viele Einträge (z. B. Sprachen): Schaltfläche mit Pfeil, öffnet ein Menü
    class Dropdown : FluentControl
    {
        string[] items = new string[0];
        int index = -1;
        public event EventHandler SelectedIndexChanged;

        public Dropdown() { AccessibleRole = AccessibleRole.ComboBox; }

        public string[] Items { get { return items; } set { items = value ?? new string[0]; Invalidate(); } }

        public int SelectedIndex
        {
            get { return index; }
            set
            {
                if (index == value) return;
                index = value;
                AccessibleDescription = index >= 0 && index < items.Length ? items[index] : "";
                Invalidate();
                if (SelectedIndexChanged != null) SelectedIndexChanged(this, EventArgs.Empty);
            }
        }

        protected override void OnClick(EventArgs e) { Open(); base.OnClick(e); }

        protected override bool IsInputKey(Keys k) { return k == Keys.Down || k == Keys.Up || base.IsInputKey(k); }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter || (e.Alt && e.KeyCode == Keys.Down)) { Open(); e.Handled = true; }
            else if (e.KeyCode == Keys.Down && index < items.Length - 1) SelectedIndex = index + 1;
            else if (e.KeyCode == Keys.Up && index > 0) SelectedIndex = index - 1;
            base.OnKeyDown(e);
        }

        void Open()
        {
            var menu = new ContextMenuStrip { Renderer = new MenuRenderer(Pal), Font = Font, ShowImageMargin = true };
            for (int i = 0; i < items.Length; i++)
            {
                int n = i;
                var it = new ToolStripMenuItem(items[i]) { Checked = i == index, AutoSize = false, Height = 30, Width = Math.Max(Width, 160) };
                it.Click += delegate { SelectedIndex = n; };
                menu.Items.Add(it);
            }
            menu.Closed += delegate { BeginInvoke(new Action(menu.Dispose)); };
            menu.Show(this, new Point(0, Height + 2));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = Begin(e);
            var r = new RectangleF(1, 1, Width - 2, Height - 2);
            Color fill = Pressed ? Ui.Mix(Pal.Card, Pal.Text, 0.08f) : Hover ? Ui.Mix(Pal.Card, Pal.Text, 0.04f) : Pal.Card;
            using (var p = Ui.Round(r, 6))
            {
                using (var b = new SolidBrush(fill)) g.FillPath(b, p);
                using (var pen = new Pen(Pal.Border)) g.DrawPath(pen, p);
            }
            string text = index >= 0 && index < items.Length ? items[index] : "";
            TextRenderer.DrawText(g, text, Font, new Rectangle(10, 0, Width - 34, Height), Pal.Text, fill,
                TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            float cx = Width - 18, cy = Height / 2f;
            using (var pen = new Pen(Pal.SubText, 1.5f))
                g.DrawLines(pen, new[] { new PointF(cx - 4, cy - 2), new PointF(cx, cy + 2), new PointF(cx + 4, cy - 2) });
            FocusRing(g, new RectangleF(0.5f, 0.5f, Width - 1, Height - 1), 7);
        }
    }

    // Menü in den Farben des Designs (statt grauem Standardmenü)
    class MenuRenderer : ToolStripProfessionalRenderer
    {
        readonly Palette p;
        public MenuRenderer(Palette pal) { p = pal; RoundedEdges = false; }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            using (var b = new SolidBrush(p.Card)) e.Graphics.FillRectangle(b, e.AffectedBounds);
        }

        protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
        {
            using (var b = new SolidBrush(p.Card)) e.Graphics.FillRectangle(b, e.AffectedBounds);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            using (var pen = new Pen(p.Border)) e.Graphics.DrawRectangle(pen, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            var g = e.Graphics;
            using (var b = new SolidBrush(p.Card)) g.FillRectangle(b, 0, 0, e.Item.Width, e.Item.Height);
            if (!e.Item.Selected) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = Ui.Round(new RectangleF(4, 2, e.Item.Width - 8, e.Item.Height - 4), 4))
            using (var b = new SolidBrush(Ui.Mix(p.Card, p.Text, 0.08f)))
                g.FillPath(b, path);
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = p.Text;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            var g = e.Graphics;
            var r = e.ImageRectangle;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var pen = new Pen(p.Accent, 2f))
                g.DrawLines(pen, new[] { new PointF(r.X + 3, r.Y + r.Height / 2f), new PointF(r.X + r.Width * 0.42f, r.Bottom - 4),
                                         new PointF(r.Right - 3, r.Y + 4) });
        }
    }

    // Schieberegler (Windows-11-Stil: Akzent-Spur, runder Griff)
    class FluentSlider : FluentControl
    {
        int min = 0, max = 100, val;
        bool drag;
        public event EventHandler ValueChanged;

        public FluentSlider() { AccessibleRole = AccessibleRole.Slider; }

        public int Minimum { get { return min; } set { min = value; Invalidate(); } }
        public int Maximum { get { return max; } set { max = value; Invalidate(); } }

        public int Value
        {
            get { return val; }
            set
            {
                int v = Math.Max(min, Math.Min(max, value));
                if (v == val) return;
                val = v;
                AccessibleDescription = v.ToString(CultureInfo.InvariantCulture);
                Invalidate();
                if (ValueChanged != null) ValueChanged(this, EventArgs.Empty);
            }
        }

        float X(int v) { return 11 + (Width - 22) * (v - min) / (float)Math.Max(1, max - min); }
        int At(int x) { return min + (int)Math.Round((x - 11) * (max - min) / (float)Math.Max(1, Width - 22)); }

        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); drag = true; Value = At(e.X); }
        protected override void OnMouseMove(MouseEventArgs e) { if (drag) Value = At(e.X); base.OnMouseMove(e); }
        protected override void OnMouseUp(MouseEventArgs e) { drag = false; base.OnMouseUp(e); }
        protected override void OnMouseWheel(MouseEventArgs e) { Value += e.Delta > 0 ? 1 : -1; base.OnMouseWheel(e); }

        protected override bool IsInputKey(Keys k)
        {
            return k == Keys.Left || k == Keys.Right || k == Keys.Up || k == Keys.Down || base.IsInputKey(k);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Left: case Keys.Down: Value -= 1; break;
                case Keys.Right: case Keys.Up: Value += 1; break;
                case Keys.PageDown: Value -= 8; break;
                case Keys.PageUp: Value += 8; break;
                case Keys.Home: Value = min; break;
                case Keys.End: Value = max; break;
            }
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = Begin(e);
            float cy = Height / 2f, x = X(val);
            using (var p = Ui.Round(new RectangleF(11, cy - 2, Width - 22, 4), 2))
            using (var b = new SolidBrush(Pal.SubText)) g.FillPath(b, p);
            using (var p = Ui.Round(new RectangleF(11, cy - 2, Math.Max(4, x - 11), 4), 2))
            using (var b = new SolidBrush(Pal.Accent)) g.FillPath(b, p);
            using (var b = new SolidBrush(Pal.Card)) g.FillEllipse(b, x - 10, cy - 10, 20, 20);
            using (var pen = new Pen(Pal.Border)) g.DrawEllipse(pen, x - 10, cy - 10, 20, 20);
            float k = Pressed ? 8 : Hover ? 12 : 10;
            using (var b = new SolidBrush(Pal.Accent)) g.FillEllipse(b, x - k / 2, cy - k / 2, k, k);
            FocusRing(g, new RectangleF(x - 13, cy - 13, 26, 26), 13);
        }
    }

    // Stärke-Balken mit runden Enden
    class StrengthBar : Control
    {
        Palette pal = Palette.Light;
        int value;
        Color bar = Color.Green;

        public StrengthBar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint, true);
        }

        public void SetPalette(Palette p) { pal = p; Invalidate(); }
        public void Set(int percent, Color color) { value = Math.Max(0, Math.Min(100, percent)); bar = color; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Ui.Bg(this, pal));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float h = Height;
            using (var p = Ui.Round(new RectangleF(0, 0, Width, h), h / 2))
            using (var b = new SolidBrush(Ui.Mix(pal.Card, pal.Text, 0.1f))) g.FillPath(b, p);
            if (value <= 0) return;
            using (var p = Ui.Round(new RectangleF(0, 0, Math.Max(h, Width * value / 100f), h), h / 2))
            using (var b = new SolidBrush(bar)) g.FillPath(b, p);
        }
    }

    // Eingabefeld mit abgerundetem Rahmen und Akzent-Linie unten bei Fokus
    class InputBox : Panel
    {
        public readonly TextBox Box = new TextBox { BorderStyle = BorderStyle.None };
        Palette pal = Palette.Light;

        public InputBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint, true);
            Padding = new Padding(10, 8, 10, 6);
            Controls.Add(Box);
            Box.Dock = DockStyle.Fill;
            Box.GotFocus += delegate { Invalidate(); };
            Box.LostFocus += delegate { Invalidate(); };
            Cursor = Cursors.IBeam;
            Click += delegate { Box.Focus(); };
        }

        public void SetPalette(Palette p) { pal = p; Box.ForeColor = p.Text; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Ui.Bg(this, pal));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Box.BackColor = pal.Input;
            using (var p = Ui.Round(new RectangleF(0.5f, 0.5f, Width - 1, Height - 1), 5))
            {
                using (var b = new SolidBrush(pal.Input)) g.FillPath(b, p);
                using (var pen = new Pen(pal.Border)) g.DrawPath(pen, p);
            }
            bool focus = Box.Focused;
            g.SmoothingMode = SmoothingMode.None;
            using (var pen = new Pen(focus ? pal.Accent : pal.SubText, focus ? 2f : 1f))
                g.DrawLine(pen, 4, Height - (focus ? 1.5f : 1f), Width - 5, Height - (focus ? 1.5f : 1f));
        }
    }

    class MainForm : Form
    {
        CardPanel cardPw, cardLen, cardChars;
        TextBox txtPassword, txtLength;
        InputBox inLength, inCustom;
        FluentSlider sldLength;
        ToggleSwitch chkUpper, chkLower, chkDigits, chkSymbols, chkAmbiguous, chkLayout, chkCustom, chkAutoClear;
        TextBox txtCustom;
        Label lblLen, lblChars, lblStrength, lblStatus;
        StrengthBar barStrength;
        FluentButton btnGenerate, btnCopy, btnGenCopy;
        Dropdown cmbLanguage;
        Segmented cmbTheme;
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
            Font = Ui.Font(10f);
            ClientSize = new Size(520, 724);
            try
            {
                using (var s = typeof(MainForm).Assembly.GetManifestResourceStream("PWGen.ico"))
                    if (s != null) Icon = new Icon(s);
            }
            catch { }
            tips = new ToolTip { AutoPopDelay = 20000 };
            const int X = 24, W = 472, CW = W - 32;

            // Passwort-Karte: Passwort groß, darunter die Stärke
            cardPw = new CardPanel { Location = new Point(X, 20), Size = new Size(W, 148) };
            txtPassword = new TextBox
            {
                Location = new Point(16, 18), Size = new Size(CW, 64), ReadOnly = true, Multiline = true, WordWrap = true,
                BorderStyle = BorderStyle.None, TextAlign = HorizontalAlignment.Center, TabStop = false,
                Font = new Font("Consolas", 16f)
            };
            barStrength = new StrengthBar { Location = new Point(16, 96), Size = new Size(CW, 6) };
            lblStrength = new Label { Location = new Point(14, 112), Size = new Size(CW + 4, 22), Font = Ui.Font(9f) };
            cardPw.Controls.AddRange(new Control[] { txtPassword, barStrength, lblStrength });

            // Länge
            lblLen = AddLabel(X, 186);
            cardLen = new CardPanel { Location = new Point(X, 208), Size = new Size(W, 60) };
            sldLength = new FluentSlider { Location = new Point(12, 12), Size = new Size(CW - 80, 36), Minimum = 4, Maximum = 128 };
            inLength = new InputBox { Location = new Point(W - 16 - 66, 12), Size = new Size(66, 36) };
            txtLength = inLength.Box;
            txtLength.TextAlign = HorizontalAlignment.Center;
            txtLength.MaxLength = 3;
            sldLength.Value = 20;
            txtLength.Text = "20";
            sldLength.ValueChanged += delegate
            {
                string s = sldLength.Value.ToString(CultureInfo.InvariantCulture);
                if (txtLength.Text != s && !txtLength.Focused) txtLength.Text = s;
                OnOptionsChanged();
            };
            txtLength.TextChanged += delegate
            {
                int n;
                if (int.TryParse(txtLength.Text, out n) && n >= 4 && n <= 128) sldLength.Value = n;
            };
            txtLength.Leave += delegate { txtLength.Text = sldLength.Value.ToString(CultureInfo.InvariantCulture); };
            cardLen.Controls.AddRange(new Control[] { sldLength, inLength });

            // Zeichen
            lblChars = AddLabel(X, 286);
            cardChars = new CardPanel { Location = new Point(X, 308), Size = new Size(W, 206) };
            int half = (W - 32) / 2;
            chkUpper = MakeSwitch(16, 12, half, true);
            chkLower = MakeSwitch(16 + half + 8, 12, half - 8, true);
            chkDigits = MakeSwitch(16, 46, half, true);
            chkSymbols = MakeSwitch(16 + half + 8, 46, half - 8, true);
            chkAmbiguous = MakeSwitch(16, 80, CW, false);
            chkLayout = MakeSwitch(16, 114, CW, true);
            chkCustom = MakeSwitch(16, 156, 160, false);
            inCustom = new InputBox { Location = new Point(180, 152), Size = new Size(W - 196, 36) };
            txtCustom = inCustom.Box;
            txtCustom.Font = new Font("Consolas", 10.5f);
            txtCustom.TextChanged += delegate { if (!loading && txtCustom.Text.Length > 0) chkCustom.Checked = true; OnOptionsChanged(); };
            cardChars.Controls.AddRange(new Control[] { chkUpper, chkLower, chkDigits, chkSymbols, chkAmbiguous, chkLayout, chkCustom, inCustom });

            chkAutoClear = new ToggleSwitch { Location = new Point(X, 526), Size = new Size(W, 30), Checked = true };
            chkAutoClear.CheckedChanged += delegate { SaveSettings(); };

            // Schaltflächen
            btnGenerate = new FluentButton { Location = new Point(X, 570), Size = new Size(140, 40) };
            btnCopy = new FluentButton { Location = new Point(X + 148, 570), Size = new Size(110, 40) };
            btnGenCopy = new FluentButton { Accent = true, Location = new Point(X + 266, 570), Size = new Size(W - 266, 40),
                                            Font = Ui.Font(10f, FontStyle.Bold) };
            btnGenerate.Click += delegate { GeneratePassword(); };
            btnCopy.Click += delegate { CopyPassword(); };
            btnGenCopy.Click += delegate { if (GeneratePassword()) CopyPassword(); };

            lblStatus = new Label { Location = new Point(X - 2, 618), Size = new Size(W + 4, 22), Font = Ui.Font(9f) };

            // Fußzeile: Sprache, Design, Copyright
            cmbLanguage = new Dropdown { Location = new Point(X, 650), Size = new Size(170, 34), Font = Ui.Font(9.5f) };
            cmbLanguage.Items = Strings.All.ConvertAll(l => l.Name).ToArray();
            cmbLanguage.SelectedIndexChanged += delegate
            {
                if (cmbLanguage.SelectedIndex < 0) return;
                var l = Strings.All[cmbLanguage.SelectedIndex];
                if (l == Strings.Current) return;
                Strings.Current = l;
                ApplyLanguage();
                SaveSettings();
            };
            cmbTheme = new Segmented { Location = new Point(X + W - 210, 650), Size = new Size(210, 34), Font = Ui.Font(9f) };
            cmbTheme.SelectedIndexChanged += delegate
            {
                if (loading || cmbTheme.SelectedIndex < 0) return;
                themeMode = ThemeCodes[cmbTheme.SelectedIndex];
                ApplyTheme();
                SaveSettings();
            };
            var ver = typeof(MainForm).Assembly.GetName().Version;
            lblCopy = new Label
            {
                Text = string.Format("PWGen {0}.{1}.{2}  ·  © 2026 René Leitner", ver.Major, ver.Minor, ver.Build),
                Location = new Point(X - 2, 696), Size = new Size(W + 4, 20), Font = Ui.Font(8.5f)
            };
            tips.SetToolTip(lblCopy, "Copyright © 2026 René Leitner");

            Controls.AddRange(new Control[] { cardPw, cardLen, cardChars, chkAutoClear, btnGenerate, btnCopy, btnGenCopy,
                                              lblStatus, cmbLanguage, cmbTheme, lblCopy });
            int tab = 0;
            foreach (Control c in new Control[] { cardLen, cardChars, chkAutoClear, btnGenCopy, btnGenerate, btnCopy, cmbLanguage, cmbTheme })
                c.TabIndex = tab++;
            cardPw.TabStop = false;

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
                else if (e.Control && e.KeyCode == Keys.C && !txtCustom.Focused && !txtLength.Focused) { CopyPassword(); e.Handled = true; }
                else if (e.KeyCode == Keys.Enter && !txtCustom.Focused && !txtLength.Focused && !(ActiveControl is FluentControl))
                {
                    if (GeneratePassword()) CopyPassword();
                    e.Handled = true;
                }
            };
            FormClosing += delegate { if (clearTimer.Enabled) ClearClipboardIfOurs(); SaveSettings(); };
            Shown += delegate { btnGenCopy.Focus(); };

            Strings.Current = Strings.Default();
            LoadSettings();
            loading = true;
            cmbLanguage.SelectedIndex = Strings.All.IndexOf(Strings.Current);
            txtLength.Text = sldLength.Value.ToString(CultureInfo.InvariantCulture);
            loading = false;
            ApplyLanguage();
            ApplyTheme();
        }

        Label AddLabel(int x, int y)
        {
            var l = new Label { Location = new Point(x - 2, y), AutoSize = true, Font = Ui.Font(9f, FontStyle.Bold) };
            Controls.Add(l);
            return l;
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
            txtPassword.BackColor = pal.Card;
            txtPassword.ForeColor = pal.Text;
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
                if (c is CardPanel) ((CardPanel)c).SetPalette(pal);
                else if (c is FluentControl) ((FluentControl)c).SetPalette(pal);
                else if (c is InputBox) ((InputBox)c).SetPalette(pal);
                else if (c is StrengthBar) ((StrengthBar)c).SetPalette(pal);
                else if (c is Label) { c.BackColor = parent.BackColor; c.ForeColor = pal.SubText; }
                if (c.HasChildren && !(c is InputBox)) StyleTree(c);
            }
        }

        ToggleSwitch MakeSwitch(int x, int y, int w, bool isChecked)
        {
            var c = new ToggleSwitch { Location = new Point(x, y), Size = new Size(w, 30), Checked = isChecked };
            c.CheckedChanged += delegate { OnOptionsChanged(); };
            return c;
        }

        static string T(string key) { return Strings.T(key); }

        // Alle Texte in der aktuellen Sprache setzen
        void ApplyLanguage()
        {
            SuspendLayout();
            Text = T("Title");
            lblLen.Text = T("Length");
            lblChars.Text = T("Chars");
            chkUpper.Text = T("Upper");
            chkLower.Text = T("Lower");
            chkDigits.Text = T("Digits");
            chkSymbols.Text = T("Symbols") + " (" + Generator.Symbols.Substring(0, 6) + "…)";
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
            string[] names;
            if (!Strings.ThemeNames.TryGetValue(Strings.Current.Code, out names)) names = Strings.ThemeNames["en"];
            cmbTheme.Items = names;
            cmbTheme.SelectedIndex = Math.Max(0, Array.IndexOf(ThemeCodes, themeMode));
            loading = wasLoading;
            // Eingabefeld rechts neben "Eigene Zeichen" ausrichten
            int left = Math.Max(150, chkCustom.Left + 52 + TextRenderer.MeasureText(chkCustom.Text, chkCustom.Font).Width + 12);
            chkCustom.Width = left - chkCustom.Left;
            inCustom.Left = left;
            inCustom.Width = cardChars.Width - 16 - left;
            ResumeLayout(true);
            lblStatus.Text = "";
            GeneratePassword();
        }

        // Passwort-Schrift so wählen, dass es in höchstens drei Zeilen passt, und senkrecht mittig setzen
        void FitPasswordFont()
        {
            string text = txtPassword.Text.Length == 0 ? " " : txtPassword.Text;
            int aw = cardPw.Width - 32, ah = 64, lines = 1, lh = 20;
            float size = 16f;
            for (; size > 9f; size -= 1f)
                using (var f = new Font("Consolas", size))
                {
                    var sz = TextRenderer.MeasureText(text, f, new Size(aw - 8, int.MaxValue),
                        TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
                    lh = f.Height;
                    lines = Math.Max(1, (sz.Height + lh - 1) / lh);
                    if (sz.Height <= ah) break;
                }
            if (size <= 9f)
                using (var f = new Font("Consolas", 9f))
                {
                    lh = f.Height;
                    lines = Math.Max(1, (TextRenderer.MeasureText(text, f, new Size(aw - 8, int.MaxValue),
                        TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl).Height + lh - 1) / lh);
                    size = 9f;
                }
            if (Math.Abs(txtPassword.Font.Size - size) > 0.1f) txtPassword.Font = new Font("Consolas", size);
            int th = Math.Min(ah, lines * lh);
            txtPassword.SetBounds(16, 18 + (ah - th) / 2, aw, th + 2);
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
                FitPasswordFont();
                barStrength.Set(0, pal.Error);
                lblStrength.Text = T("NoGroup");
                lblStrength.ForeColor = pal.Error;
                return false;
            }
            int len = sldLength.Value;
            txtPassword.Text = Generator.Generate(len, groups);
            FitPasswordFont();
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
            barStrength.Set((int)Math.Min(100, bits / 128.0 * 100), col);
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
                        case "Length": int n; if (int.TryParse(v, out n)) sldLength.Value = Math.Max(4, Math.Min(128, n)); break;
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
                    "Length=" + sldLength.Value,
                    "Upper=" + B(chkUpper), "Lower=" + B(chkLower), "Digits=" + B(chkDigits),
                    "Symbols=" + B(chkSymbols), "ExcludeAmbiguous=" + B(chkAmbiguous), "LayoutSafe=" + B(chkLayout),
                    "UseCustom=" + B(chkCustom), "Custom=" + txtCustom.Text,
                    "AutoClear=" + B(chkAutoClear)
                }, Encoding.UTF8);
            }
            catch { } // z. B. schreibgeschützter USB-Stick: einfach ohne Speichern weiter
        }

        static string B(ToggleSwitch c) { return c.Checked ? "1" : "0"; }
    }
}
