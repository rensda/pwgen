// PWGen – Password Generator for macOS (SwiftUI, macOS 13+)
// Copyright © 2026 René Leitner
// SPDX-License-Identifier: Apache-2.0 OR MIT
// Build: ./build-mac.sh

import SwiftUI
import AppKit

// MARK: - Generator

enum Generator {
    static let upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
    static let lower = "abcdefghijklmnopqrstuvwxyz"
    static let digits = "0123456789"
    static let symbols = "!@#$%^&*()-_=+[]{};:,.<>?/~"
    static let ambiguous = "0O1lI|`'\""

    /// Special characters on the same key on German (QWERTZ) and US (QWERTY) keyboards
    static let layoutSafeSymbols = "!$%,."

    /// true if the character is typed with the same key on German and US keyboards.
    /// Y/Z are swapped, most special characters are elsewhere.
    static func isLayoutSafe(_ c: Character) -> Bool {
        if "yYzZ".contains(c) { return false }
        if c.isASCII && (c.isLetter || c.isNumber) { return true }
        return layoutSafeSymbols.contains(c)
    }

    static func filter(_ chars: String, excludeAmbiguous: Bool, layoutSafe: Bool) -> [Character] {
        var result: [Character] = []
        for c in chars {
            if layoutSafe && !isLayoutSafe(c) { continue }
            if excludeAmbiguous && ambiguous.contains(c) { continue }
            if c.isWhitespace || result.contains(c) { continue }
            result.append(c)
        }
        return result
    }

    /// Every selected group appears at least once, the rest is random, then shuffled.
    /// SystemRandomNumberGenerator is cryptographically secure on Apple platforms;
    /// randomElement/shuffle are free of modulo bias.
    static func generate(length: Int, groups: [[Character]]) -> String {
        var rng = SystemRandomNumberGenerator()
        var pool: [Character] = []
        for g in groups { for c in g where !pool.contains(c) { pool.append(c) } }
        guard !pool.isEmpty else { return "" }
        var out: [Character] = []
        if length >= groups.count {
            for g in groups { out.append(g.randomElement(using: &rng)!) }
        }
        while out.count < length { out.append(pool.randomElement(using: &rng)!) }
        out.shuffle(using: &rng)
        return String(out)
    }
}

// MARK: - Localization

struct AppLanguage: Identifiable, Hashable {
    let code: String
    let name: String
    var id: String { code }
}

enum L10n {
    static let languages: [AppLanguage] = [
        AppLanguage(code: "en", name: "English"),
        AppLanguage(code: "de", name: "Deutsch"),
        AppLanguage(code: "fr", name: "Français"),
        AppLanguage(code: "es", name: "Español"),
        AppLanguage(code: "zh", name: "中文 (简体)"),
        AppLanguage(code: "ja", name: "日本語"),
    ]

    static let table: [String: [String: String]] = [
        "en": [
            "Title": "PWGen – Password Generator",
            "Length": "Length",
            "Chars": "Characters",
            "Upper": "Uppercase (A-Z)",
            "Lower": "Lowercase (a-z)",
            "Digits": "Digits (0-9)",
            "Symbols": "Symbols",
            "Ambiguous": "Exclude look-alike characters (0 O 1 l I …)",
            "Layout": "Only characters identical on German and US keyboards",
            "LayoutTip": "Only allows characters that are on the same key on German (QWERTZ) and US (QWERTY) keyboards: a-x, A-X (no Y/Z), 0-9 and {0}. The password then works even with the wrong keyboard layout (FileVault login, console, remote session …).",
            "Custom": "Custom characters:",
            "AutoClear": "Clear clipboard after 30 seconds",
            "Regenerate": "Regenerate",
            "Copy": "Copy",
            "GenCopy": "Generate & Copy",
            "Language": "Language",
            "Appearance": "Appearance",
            "NoGroup": "Please select at least one character set.",
            "Strength": "Strength: {0}  ·  approx. {1} bits of entropy  ·  {2} possible characters",
            "Weak": "Weak", "Medium": "Medium", "Good": "Good", "Strong": "Strong", "VeryStrong": "Very strong",
            "Copied": "✔ Copied to clipboard",
            "CopiedClear": " (cleared in 30 s)",
            "Cleared": "Clipboard cleared",
        ],
        "de": [
            "Title": "PWGen – Passwort-Generator",
            "Length": "Länge",
            "Chars": "Zeichen",
            "Upper": "Großbuchstaben (A-Z)",
            "Lower": "Kleinbuchstaben (a-z)",
            "Digits": "Ziffern (0-9)",
            "Symbols": "Sonderzeichen",
            "Ambiguous": "Verwechselbare Zeichen ausschließen (0 O 1 l I …)",
            "Layout": "Nur Zeichen, die auf DE- und US-Tastatur gleich sind",
            "LayoutTip": "Erlaubt nur Zeichen, die auf QWERTZ (DE) und QWERTY (US) auf derselben Taste liegen: a-x, A-X (ohne Y/Z), 0-9 sowie {0}. So funktioniert das Passwort auch bei falsch eingestelltem Tastaturlayout (FileVault-Anmeldung, Konsole, Fernzugriff …).",
            "Custom": "Eigene Zeichen:",
            "AutoClear": "Zwischenablage nach 30 Sekunden leeren",
            "Regenerate": "Neu generieren",
            "Copy": "Kopieren",
            "GenCopy": "Generieren & Kopieren",
            "Language": "Sprache",
            "Appearance": "Darstellung",
            "NoGroup": "Bitte mindestens eine Zeichengruppe auswählen.",
            "Strength": "Stärke: {0}  ·  ca. {1} Bit Entropie  ·  {2} mögliche Zeichen",
            "Weak": "Schwach", "Medium": "Mittel", "Good": "Gut", "Strong": "Stark", "VeryStrong": "Sehr stark",
            "Copied": "✔ In die Zwischenablage kopiert",
            "CopiedClear": " (wird in 30 s geleert)",
            "Cleared": "Zwischenablage geleert",
        ],
        "fr": [
            "Title": "PWGen – Générateur de mots de passe",
            "Length": "Longueur",
            "Chars": "Caractères",
            "Upper": "Majuscules (A-Z)",
            "Lower": "Minuscules (a-z)",
            "Digits": "Chiffres (0-9)",
            "Symbols": "Symboles",
            "Ambiguous": "Exclure les caractères ambigus (0 O 1 l I …)",
            "Layout": "Uniquement caractères identiques clavier DE et US",
            "LayoutTip": "N'autorise que les caractères situés sur la même touche des claviers allemand (QWERTZ) et américain (QWERTY) : a-x, A-X (sans Y/Z), 0-9 et {0}. Le mot de passe fonctionne ainsi même avec une mauvaise disposition du clavier (connexion FileVault, console, session à distance …).",
            "Custom": "Caractères perso :",
            "AutoClear": "Vider le presse-papiers après 30 secondes",
            "Regenerate": "Régénérer",
            "Copy": "Copier",
            "GenCopy": "Générer & copier",
            "Language": "Langue",
            "Appearance": "Apparence",
            "NoGroup": "Veuillez sélectionner au moins un jeu de caractères.",
            "Strength": "Robustesse : {0}  ·  env. {1} bits d'entropie  ·  {2} caractères possibles",
            "Weak": "Faible", "Medium": "Moyenne", "Good": "Bonne", "Strong": "Forte", "VeryStrong": "Très forte",
            "Copied": "✔ Copié dans le presse-papiers",
            "CopiedClear": " (vidé dans 30 s)",
            "Cleared": "Presse-papiers vidé",
        ],
        "es": [
            "Title": "PWGen – Generador de contraseñas",
            "Length": "Longitud",
            "Chars": "Caracteres",
            "Upper": "Mayúsculas (A-Z)",
            "Lower": "Minúsculas (a-z)",
            "Digits": "Dígitos (0-9)",
            "Symbols": "Símbolos",
            "Ambiguous": "Excluir caracteres confusos (0 O 1 l I …)",
            "Layout": "Solo caracteres iguales en teclado alemán y EE. UU.",
            "LayoutTip": "Solo permite caracteres que están en la misma tecla en los teclados alemán (QWERTZ) y estadounidense (QWERTY): a-x, A-X (sin Y/Z), 0-9 y {0}. Así la contraseña funciona aunque la distribución del teclado sea incorrecta (inicio de sesión FileVault, consola, sesión remota …).",
            "Custom": "Caracteres propios:",
            "AutoClear": "Vaciar el portapapeles tras 30 segundos",
            "Regenerate": "Regenerar",
            "Copy": "Copiar",
            "GenCopy": "Generar & copiar",
            "Language": "Idioma",
            "Appearance": "Apariencia",
            "NoGroup": "Seleccione al menos un conjunto de caracteres.",
            "Strength": "Seguridad: {0}  ·  aprox. {1} bits de entropía  ·  {2} caracteres posibles",
            "Weak": "Débil", "Medium": "Media", "Good": "Buena", "Strong": "Fuerte", "VeryStrong": "Muy fuerte",
            "Copied": "✔ Copiado al portapapeles",
            "CopiedClear": " (se vaciará en 30 s)",
            "Cleared": "Portapapeles vaciado",
        ],
        "zh": [
            "Title": "PWGen – 密码生成器",
            "Length": "长度",
            "Chars": "字符",
            "Upper": "大写字母 (A-Z)",
            "Lower": "小写字母 (a-z)",
            "Digits": "数字 (0-9)",
            "Symbols": "特殊字符",
            "Ambiguous": "排除易混淆的字符 (0 O 1 l I …)",
            "Layout": "仅使用德语和美式键盘上相同的字符",
            "LayoutTip": "只允许在德语 (QWERTZ) 和美式 (QWERTY) 键盘上位于同一按键的字符：a-x、A-X（不含 Y/Z）、0-9 以及 {0}。这样即使键盘布局设置错误（FileVault 登录、控制台、远程会话等），密码也能正确输入。",
            "Custom": "自定义字符：",
            "AutoClear": "30 秒后清空剪贴板",
            "Regenerate": "重新生成",
            "Copy": "复制",
            "GenCopy": "生成并复制",
            "Language": "语言",
            "Appearance": "外观",
            "NoGroup": "请至少选择一种字符类型。",
            "Strength": "强度：{0}  ·  约 {1} 位熵  ·  {2} 个可用字符",
            "Weak": "弱", "Medium": "中等", "Good": "良好", "Strong": "强", "VeryStrong": "非常强",
            "Copied": "✔ 已复制到剪贴板",
            "CopiedClear": "（30 秒后清空）",
            "Cleared": "剪贴板已清空",
        ],
        "ja": [
            "Title": "PWGen – パスワード生成ツール",
            "Length": "長さ",
            "Chars": "文字",
            "Upper": "大文字 (A-Z)",
            "Lower": "小文字 (a-z)",
            "Digits": "数字 (0-9)",
            "Symbols": "記号",
            "Ambiguous": "紛らわしい文字を除外 (0 O 1 l I …)",
            "Layout": "ドイツ語と英語 (US) キーボードで同じ文字のみ",
            "LayoutTip": "ドイツ語 (QWERTZ) と英語 (US, QWERTY) キーボードで同じキーにある文字のみを使用します：a-x、A-X（Y/Z を除く）、0-9、{0}。キーボード配列の設定が違っていても（FileVault ログイン、コンソール、リモートセッションなど）正しく入力できます。",
            "Custom": "カスタム文字：",
            "AutoClear": "30 秒後にクリップボードを消去",
            "Regenerate": "再生成",
            "Copy": "コピー",
            "GenCopy": "生成してコピー",
            "Language": "言語",
            "Appearance": "外観",
            "NoGroup": "文字の種類を 1 つ以上選択してください。",
            "Strength": "強度：{0}  ·  約 {1} ビットのエントロピー  ·  使用可能な文字 {2} 種類",
            "Weak": "弱い", "Medium": "普通", "Good": "良い", "Strong": "強い", "VeryStrong": "非常に強い",
            "Copied": "✔ クリップボードにコピーしました",
            "CopiedClear": "（30 秒後に消去）",
            "Cleared": "クリップボードを消去しました",
        ],
    ]

    /// Design selection: system / light / dark
    static let themeCodes = ["system", "light", "dark"]
    static let themeNames: [String: [String]] = [
        "en": ["System", "Light", "Dark"],
        "de": ["System", "Hell", "Dunkel"],
        "fr": ["Système", "Clair", "Sombre"],
        "es": ["Sistema", "Claro", "Oscuro"],
        "zh": ["跟随系统", "浅色", "深色"],
        "ja": ["システム", "ライト", "ダーク"],
    ]

    static func t(_ key: String, _ lang: String) -> String {
        table[lang]?[key] ?? table["en"]?[key] ?? key
    }

    /// System language if supported, otherwise English
    static func systemDefault() -> String {
        for pref in Locale.preferredLanguages {
            let code = String(pref.prefix(2)).lowercased()
            if table[code] != nil { return code }
        }
        return "en"
    }
}

// MARK: - Model

/// Settings are stored in UserDefaults (domain = bundle identifier).
/// Admins can preset them via an MDM configuration profile (managed preferences).
final class Model: ObservableObject {
    static let shared = Model()
    private let defaults = UserDefaults.standard

    @Published var language: String { didSet { defaults.set(language, forKey: "Language") } }
    @Published var theme: String {
        didSet {
            defaults.set(theme, forKey: "Theme")
            applyAppearance()
        }
    }
    @Published var length: Double { didSet { if length != oldValue { defaults.set(Int(length), forKey: "Length"); regenerate() } } }
    @Published var upper: Bool { didSet { changed("Upper", upper) } }
    @Published var lower: Bool { didSet { changed("Lower", lower) } }
    @Published var digits: Bool { didSet { changed("Digits", digits) } }
    @Published var symbols: Bool { didSet { changed("Symbols", symbols) } }
    @Published var excludeAmbiguous: Bool { didSet { changed("ExcludeAmbiguous", excludeAmbiguous) } }
    @Published var layoutSafe: Bool { didSet { changed("LayoutSafe", layoutSafe) } }
    @Published var useCustom: Bool { didSet { changed("UseCustom", useCustom) } }
    @Published var custom: String {
        didSet {
            defaults.set(custom, forKey: "Custom")
            if !custom.isEmpty && !useCustom { useCustom = true } else { regenerate() }
        }
    }
    @Published var autoClear: Bool { didSet { defaults.set(autoClear, forKey: "AutoClear") } }

    @Published private(set) var password = ""
    @Published private(set) var status = ""

    private var copiedChangeCount: Int?
    private var clearWork: DispatchWorkItem?
    private var statusWork: DispatchWorkItem?

    private init() {
        // Local constant: 'self' must not be used before all properties are initialized
        let d = UserDefaults.standard
        d.register(defaults: [
            "Length": 20, "Upper": true, "Lower": true, "Digits": true, "Symbols": true,
            "ExcludeAmbiguous": false, "LayoutSafe": true, "UseCustom": false, "Custom": "", "AutoClear": true,
            "Theme": "system",
        ])
        let lang = d.string(forKey: "Language") ?? ""
        language = L10n.table[lang] != nil ? lang : L10n.systemDefault()
        let th = d.string(forKey: "Theme") ?? "system"
        theme = L10n.themeCodes.contains(th) ? th : "system"
        length = Double(min(128, max(4, d.integer(forKey: "Length"))))
        upper = d.bool(forKey: "Upper")
        lower = d.bool(forKey: "Lower")
        digits = d.bool(forKey: "Digits")
        symbols = d.bool(forKey: "Symbols")
        excludeAmbiguous = d.bool(forKey: "ExcludeAmbiguous")
        layoutSafe = d.bool(forKey: "LayoutSafe")
        useCustom = d.bool(forKey: "UseCustom")
        custom = d.string(forKey: "Custom") ?? ""
        autoClear = d.bool(forKey: "AutoClear")
        regenerate()
    }

    private func changed(_ key: String, _ value: Bool) {
        defaults.set(value, forKey: key)
        regenerate()
    }

    func t(_ key: String) -> String { L10n.t(key, language) }

    /// Sets the app appearance; nil = follow macOS (light/dark/auto)
    func applyAppearance() {
        switch theme {
        case "dark": NSApp?.appearance = NSAppearance(named: .darkAqua)
        case "light": NSApp?.appearance = NSAppearance(named: .aqua)
        default: NSApp?.appearance = nil
        }
    }

    var themeNames: [String] { L10n.themeNames[language] ?? L10n.themeNames["en"]! }

    var groups: [[Character]] {
        var g: [[Character]] = []
        if upper { g.append(Generator.filter(Generator.upper, excludeAmbiguous: excludeAmbiguous, layoutSafe: layoutSafe)) }
        if lower { g.append(Generator.filter(Generator.lower, excludeAmbiguous: excludeAmbiguous, layoutSafe: layoutSafe)) }
        if digits { g.append(Generator.filter(Generator.digits, excludeAmbiguous: excludeAmbiguous, layoutSafe: layoutSafe)) }
        if symbols { g.append(Generator.filter(Generator.symbols, excludeAmbiguous: excludeAmbiguous, layoutSafe: layoutSafe)) }
        if useCustom { g.append(Generator.filter(custom, excludeAmbiguous: excludeAmbiguous, layoutSafe: layoutSafe)) }
        return g.filter { !$0.isEmpty }
    }

    var poolSize: Int { Set(groups.joined()).count }

    var bits: Double {
        let n = poolSize
        return n > 0 ? Double(Int(length)) * log2(Double(n)) : 0
    }

    /// 0 = weak … 4 = very strong
    var level: Int {
        switch bits {
        case ..<40: return 0
        case ..<60: return 1
        case ..<80: return 2
        case ..<128: return 3
        default: return 4
        }
    }

    func regenerate() {
        let g = groups
        password = g.isEmpty ? "" : Generator.generate(length: Int(length), groups: g)
    }

    func copy() {
        guard !password.isEmpty else { return }
        let pb = NSPasteboard.general
        pb.clearContents()
        pb.setString(password, forType: .string)
        // Hint for clipboard managers not to record the password
        pb.setString("", forType: NSPasteboard.PasteboardType("org.nspasteboard.ConcealedType"))
        pb.setString("", forType: NSPasteboard.PasteboardType("org.nspasteboard.TransientType"))
        copiedChangeCount = pb.changeCount

        var msg = t("Copied")
        clearWork?.cancel()
        if autoClear {
            msg += t("CopiedClear")
            let work = DispatchWorkItem { [weak self] in self?.clearIfOurs(showStatus: true) }
            clearWork = work
            DispatchQueue.main.asyncAfter(deadline: .now() + 30, execute: work)
        }
        show(msg)
    }

    /// Clears the clipboard only if it still contains our password.
    func clearIfOurs(showStatus: Bool) {
        clearWork?.cancel()
        clearWork = nil
        let pb = NSPasteboard.general
        if let count = copiedChangeCount, pb.changeCount == count {
            pb.clearContents()
            if showStatus { show(t("Cleared")) }
        }
        copiedChangeCount = nil
    }

    var hasPendingClear: Bool { clearWork != nil }

    private func show(_ text: String) {
        status = text
        statusWork?.cancel()
        let work = DispatchWorkItem { [weak self] in self?.status = "" }
        statusWork = work
        DispatchQueue.main.asyncAfter(deadline: .now() + 3, execute: work)
    }
}

// MARK: - UI

struct ContentView: View {
    @ObservedObject var m = Model.shared

    private func t(_ key: String) -> String { m.t(key) }

    private var strengthColor: Color {
        // System colors adapt automatically to light and dark mode
        [Color.red, Color.orange, Color.yellow, Color.green, Color.mint][m.level]
    }

    private var strengthText: String {
        if m.groups.isEmpty { return t("NoGroup") }
        let rating = t(["Weak", "Medium", "Good", "Strong", "VeryStrong"][m.level])
        return t("Strength")
            .replacingOccurrences(of: "{0}", with: rating)
            .replacingOccurrences(of: "{1}", with: String(Int(m.bits.rounded())))
            .replacingOccurrences(of: "{2}", with: String(m.poolSize))
    }

    private var lengthInt: Binding<Int> {
        Binding(get: { Int(m.length) },
                set: { m.length = Double(min(128, max(4, $0))) })
    }

    private var appVersion: String {
        Bundle.main.infoDictionary?["CFBundleShortVersionString"] as? String ?? "1.4.2"
    }

    var body: some View {
        VStack(spacing: 0) {
            // Password and strength on top, settings below in the usual Mac grouped form
            VStack(spacing: 12) {
                Text(m.password.isEmpty ? " " : m.password)
                    .font(.system(size: 26, weight: .semibold, design: .monospaced))
                    .textSelection(.enabled)
                    .multilineTextAlignment(.center)
                    .lineLimit(4)
                    .minimumScaleFactor(0.45)
                    .frame(maxWidth: .infinity, minHeight: 72)
                StrengthBar(value: min(m.bits / 128.0, 1.0), color: strengthColor)
                    .frame(height: 6)
                Text(strengthText)
                    .font(.callout)
                    .foregroundColor(m.groups.isEmpty ? .red : strengthColor)
            }
            .padding(.horizontal, 24)
            .padding(.top, 20)
            .padding(.bottom, 16)
            .background(RoundedRectangle(cornerRadius: 12).fill(Color(nsColor: .controlBackgroundColor)))
            .overlay(RoundedRectangle(cornerRadius: 12).stroke(Color.secondary.opacity(0.2)))
            .padding(.horizontal, 20)
            .padding(.top, 16)

            Form {
                Section(t("Length")) {
                    HStack(spacing: 12) {
                        Slider(value: $m.length, in: 4...128, step: 1)
                        TextField("", value: lengthInt, format: .number)
                            .labelsHidden()
                            .frame(width: 52)
                            .multilineTextAlignment(.trailing)
                        Stepper("", value: $m.length, in: 4...128, step: 1)
                            .labelsHidden()
                    }
                }
                Section(t("Chars")) {
                    Toggle(t("Upper"), isOn: $m.upper)
                    Toggle(t("Lower"), isOn: $m.lower)
                    Toggle(t("Digits"), isOn: $m.digits)
                    Toggle(t("Symbols") + " (!@#$%^…)", isOn: $m.symbols)
                    Toggle(t("Ambiguous"), isOn: $m.excludeAmbiguous)
                    Toggle(t("Layout"), isOn: $m.layoutSafe)
                        .help(t("LayoutTip").replacingOccurrences(of: "{0}", with: Generator.layoutSafeSymbols))
                    Toggle(t("Custom"), isOn: $m.useCustom)
                    TextField(t("Custom"), text: $m.custom)
                        .labelsHidden()
                        .font(.system(.body, design: .monospaced))
                }
                Section {
                    Toggle(t("AutoClear"), isOn: $m.autoClear)
                } footer: {
                    Text(m.status.isEmpty ? " " : m.status)
                        .font(.callout)
                        .foregroundColor(.green)
                }
            }
            .formStyle(.grouped)
            .toggleStyle(.switch)
        }
        .frame(width: 520, height: 760)
        .navigationTitle(t("Title"))
        .toolbar {
            ToolbarItemGroup(placement: .primaryAction) {
                Button { m.regenerate() } label: { Label(t("Regenerate"), systemImage: "arrow.clockwise") }
                    .help(t("Regenerate"))
                    .keyboardShortcut("r", modifiers: .command)
                Button { m.copy() } label: { Label(t("Copy"), systemImage: "doc.on.doc") }
                    .help(t("Copy"))
                    .keyboardShortcut("c", modifiers: [.command, .shift])
                Button {
                    m.regenerate()
                    m.copy()
                } label: { Text(t("GenCopy")).bold() }
                    .keyboardShortcut(.defaultAction)
                    .buttonStyle(.borderedProminent)
                    .tint(Color(red: 79 / 255, green: 70 / 255, blue: 229 / 255))
                    .disabled(m.groups.isEmpty)
            }
        }
        .onAppear { m.applyAppearance() }
    }
}

/// Rounded strength bar (colour changes with the strength)
struct StrengthBar: View {
    let value: Double
    let color: Color

    var body: some View {
        GeometryReader { geo in
            ZStack(alignment: .leading) {
                Capsule().fill(Color.secondary.opacity(0.2))
                Capsule().fill(color).frame(width: max(geo.size.height, geo.size.width * value))
            }
        }
    }
}

/// Language and appearance live in the standard Settings window (PWGen → Settings…, ⌘,)
struct SettingsView: View {
    @ObservedObject var m = Model.shared

    private var appVersion: String {
        Bundle.main.infoDictionary?["CFBundleShortVersionString"] as? String ?? "1.4.2"
    }

    var body: some View {
        Form {
            Picker(m.t("Language"), selection: $m.language) {
                ForEach(L10n.languages) { lang in Text(lang.name).tag(lang.code) }
            }
            Picker(m.t("Appearance"), selection: $m.theme) {
                ForEach(Array(L10n.themeCodes.enumerated()), id: \.offset) { index, code in
                    Text(m.themeNames[index]).tag(code)
                }
            }
            Text("PWGen \(appVersion)  ·  © 2026 René Leitner")
                .font(.caption)
                .foregroundColor(.secondary)
        }
        .formStyle(.grouped)
        .frame(width: 400)
        .fixedSize()
    }
}

// MARK: - App

final class AppDelegate: NSObject, NSApplicationDelegate {
    func applicationShouldTerminateAfterLastWindowClosed(_ sender: NSApplication) -> Bool { true }

    func applicationWillTerminate(_ notification: Notification) {
        // Do not leave the password in the clipboard when quitting
        if Model.shared.hasPendingClear { Model.shared.clearIfOurs(showStatus: false) }
    }
}

@main
struct PWGenApp: App {
    @NSApplicationDelegateAdaptor(AppDelegate.self) var appDelegate

    var body: some Scene {
        WindowGroup {
            ContentView()
        }
        .windowResizability(.contentSize)
        .commands {
            CommandGroup(replacing: .newItem) {}
        }

        Settings {
            SettingsView()
        }
    }
}
