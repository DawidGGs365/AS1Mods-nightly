using System.Collections.Generic;

namespace UnofficialUpdate
{
    /// <summary>
    /// Translations for <see cref="Loc"/> (Mods tab, save dialog and messages, water tooltip, Dosage Tracker, Skilled Helpers).
    /// Column order: pl, de, fr, it, es, pt-BR, ru, tr, ja, ko, zh-CN, zh-TW.
    /// </summary>
    internal static class Strings
    {
        internal static Dictionary<string, string[]> Build() => new Dictionary<string, string[]>
        {

            ["All changes will be saved automatically."] = new[]
            {
                "Wszystkie zmiany zostaną zapisane automatycznie.", "Alle Änderungen werden automatisch gespeichert.",
                "Toutes les modifications seront enregistrées automatiquement.", "Tutte le modifiche verranno salvate automaticamente.",
                "Todos los cambios se guardarán automáticamente.", "Todas as alterações serão salvas automaticamente.",
                "Все изменения будут сохранены автоматически.", "Tüm değişiklikler otomatik olarak kaydedilecek.",
                "すべての変更は自動的に保存されます。", "모든 변경 사항이 자동으로 저장됩니다.", "所有更改将自动保存。", "所有變更將自動儲存。",
            },
            ["Couldn't save the game"] = new[]
            {
                "Nie udało się zapisać gry", "Spiel konnte nicht gespeichert werden", "Impossible d'enregistrer la partie",
                "Impossibile salvare la partita", "No se pudo guardar la partida", "Não foi possível salvar o jogo",
                "Не удалось сохранить игру", "Oyun kaydedilemedi", "ゲームを保存できませんでした", "게임을 저장할 수 없습니다",
                "无法保存游戏", "無法儲存遊戲",
            },

            ["now"] = new[] { "teraz", "jetzt", "à faire", "ora", "ahora", "agora", "сейчас", "şimdi", "今", "지금", "现在", "現在" },
            ["almost ready"] = new[] { "za chwilę", "gleich", "bientôt", "a breve", "ya casi", "quase", "скоро", "az kaldı", "まもなく", "곧", "即将", "即將" },
            ["in {0} min"] = new[] { "za {0} min", "in {0} Min.", "dans {0} min", "tra {0} min", "en {0} min", "em {0} min", "через {0} мин", "{0} dk sonra", "あと{0}分", "{0}분 후", "{0}分钟后", "{0}分鐘後" },

            ["Skilled"] = new[] { "Uzdolniony", "Fachkraft", "Pro", "Specialista", "Profesional", "Profissional", "Специалист", "Yetenekli", "熟練", "숙련", "熟练", "熟練" },
            ["Expert"] = new[] { "Elitarny", "Profi", "Expert", "Fuoriclasse", "Especialista", "Especialista", "Эксперт", "Uzman", "エキスパート", "전문가", "专家", "專家" },

            ["{[NAME]} {[SURNAME]} gave {[ANIMALNAME]} a dose of {[MEDICINE]} (${[AMOUNT]})."] = new[]
            {
                "{[ANIMALNAME]}: podano {[MEDICINE]} ({[NAME]} {[SURNAME]}, ${[AMOUNT]}).",
                "{[NAME]} {[SURNAME]} hat {[ANIMALNAME]} eine Dosis {[MEDICINE]} gegeben (${[AMOUNT]}).",
                "{[NAME]} {[SURNAME]} a donné une dose de {[MEDICINE]} à {[ANIMALNAME]} (${[AMOUNT]}).",
                "{[NAME]} {[SURNAME]} ha dato a {[ANIMALNAME]} una dose di {[MEDICINE]} (${[AMOUNT]}).",
                "{[NAME]} {[SURNAME]} ha dado a {[ANIMALNAME]} una dosis de {[MEDICINE]} (${[AMOUNT]}).",
                "{[NAME]} {[SURNAME]} deu a {[ANIMALNAME]} uma dose de {[MEDICINE]} (${[AMOUNT]}).",
                "{[ANIMALNAME]}: дана доза — {[MEDICINE]} ({[NAME]} {[SURNAME]}, ${[AMOUNT]}).",
                "{[NAME]} {[SURNAME]}, {[ANIMALNAME]} için bir doz {[MEDICINE]} verdi (${[AMOUNT]}).",
                "{[NAME]} {[SURNAME]}が{[ANIMALNAME]}に{[MEDICINE]}を投与しました（${[AMOUNT]}）。",
                "{[NAME]} {[SURNAME]}님이 {[ANIMALNAME]}에게 {[MEDICINE]}을(를) 투여했습니다 (${[AMOUNT]}).",
                "{[NAME]} {[SURNAME]} 给 {[ANIMALNAME]} 用了一剂{[MEDICINE]}（${[AMOUNT]}）。",
                "{[NAME]} {[SURNAME]} 給 {[ANIMALNAME]} 用了一劑{[MEDICINE]}（${[AMOUNT]}）。",
            },
            ["{[NAME]} {[SURNAME]} diagnosed {[ANIMALNAME]}: {[DISEASE]}."] = new[]
            {
                "{[ANIMALNAME]}: zdiagnozowano {[DISEASE]} ({[NAME]} {[SURNAME]}).",
                "{[NAME]} {[SURNAME]} hat bei {[ANIMALNAME]} diagnostiziert: {[DISEASE]}.",
                "{[NAME]} {[SURNAME]} a diagnostiqué {[ANIMALNAME]} : {[DISEASE]}.",
                "{[NAME]} {[SURNAME]} ha diagnosticato a {[ANIMALNAME]}: {[DISEASE]}.",
                "{[NAME]} {[SURNAME]} ha diagnosticado a {[ANIMALNAME]}: {[DISEASE]}.",
                "{[NAME]} {[SURNAME]} diagnosticou {[ANIMALNAME]}: {[DISEASE]}.",
                "{[ANIMALNAME]}: поставлен диагноз — {[DISEASE]} ({[NAME]} {[SURNAME]}).",
                "{[NAME]} {[SURNAME]}, {[ANIMALNAME]} için teşhis koydu: {[DISEASE]}.",
                "{[NAME]} {[SURNAME]}が{[ANIMALNAME]}を診断しました：{[DISEASE]}",
                "{[NAME]} {[SURNAME]}님이 {[ANIMALNAME]}을(를) 진단했습니다: {[DISEASE]}",
                "{[NAME]} {[SURNAME]} 诊断了 {[ANIMALNAME]}：{[DISEASE]}。",
                "{[NAME]} {[SURNAME]} 診斷了 {[ANIMALNAME]}：{[DISEASE]}。",
            },
            // ---- Mods tab, save messages, water tooltip
            ["Mods"] = new[]
            {
                "Mody", "Mods", "Mods", "Mod", "Mods", "Mods",
                "Моды", "Modlar", "MOD", "모드", "模组", "模組",
            },
            ["Extras"] = new[]
            {
                "Dodatki", "Extras", "Bonus", "Extra", "Extras", "Extras",
                "Дополнительно", "Ekstralar", "その他", "추가 기능", "附加功能", "附加功能",
            },
            ["Jump"] = new[]
            {
                "Skakanie", "Springen", "Saut", "Salto", "Salto", "Pulo",
                "Прыжок", "Zıplama", "ジャンプ", "점프", "跳跃", "跳躍",
            },
            ["Jump force"] = new[]
            {
                "Siła skoku", "Sprungkraft", "Puissance du saut", "Forza del salto", "Fuerza de salto", "Força do pulo",
                "Сила прыжка", "Zıplama gücü", "ジャンプ力", "점프 힘", "跳跃力度", "跳躍力道",
            },
            ["Walking speed boost"] = new[]
            {
                "Szybsze chodzenie", "Schnelleres Gehen", "Marche accélérée", "Camminata più veloce", "Caminar más rápido", "Caminhada mais rápida",
                "Ускорение ходьбы", "Yürüme hızı artışı", "移動速度ブースト", "걷기 속도 증가", "行走加速", "行走加速",
            },
            ["Walking speed multiplier"] = new[]
            {
                "Mnożnik szybkości chodzenia", "Gehtempo-Multiplikator", "Multiplicateur de vitesse de marche", "Moltiplicatore velocità di camminata", "Multiplicador de velocidad al caminar", "Multiplicador da velocidade de caminhada",
                "Множитель скорости ходьбы", "Yürüme hızı çarpanı", "移動速度の倍率", "걷기 속도 배율", "行走速度倍率", "行走速度倍率",
            },
            ["Show save popup"] = new[]
            {
                "Powiadomienia o zapisie", "Speichermeldung anzeigen", "Afficher la notification de sauvegarde", "Mostra avviso di salvataggio", "Mostrar aviso de guardado", "Mostrar aviso de salvamento",
                "Уведомление о сохранении", "Kayıt bildirimini göster", "セーブ通知を表示", "저장 알림 표시", "显示保存提示", "顯示儲存提示",
            },
            ["Save when quitting"] = new[]
            {
                "Zapisz przy wyjściu", "Beim Beenden speichern", "Sauvegarder en quittant", "Salva all'uscita", "Guardar al salir", "Salvar ao sair",
                "Сохранять при выходе", "Çıkarken kaydet", "終了時にセーブ", "종료할 때 저장", "退出时保存", "退出時儲存",
            },
            ["Save to the currently loaded save"] = new[]
            {
                "Zapisuj do obecnie wczytanego zapisu", "In geladenen Spielstand speichern", "Écraser la sauvegarde chargée", "Salva nel salvataggio caricato", "Guardar en la partida cargada", "Salvar no jogo carregado",
                "Сохранять в загруженный файл", "Yüklü kayda kaydet", "読み込んだデータに上書き", "불러온 저장 파일에 저장", "保存到当前读取的存档", "儲存到目前載入的存檔",
            },
            ["Save file name"] = new[]
            {
                "Nazwa pliku zapisu", "Name der Speicherdatei", "Nom du fichier de sauvegarde", "Nome del file di salvataggio", "Nombre del archivo de guardado", "Nome do arquivo de salvamento",
                "Имя файла сохранения", "Kayıt dosyası adı", "セーブファイル名", "저장 파일 이름", "存档文件名", "存檔名稱",
            },
            ["Save game now"] = new[]
            {
                "Zapisz grę teraz", "Spiel jetzt speichern", "Sauvegarder maintenant", "Salva la partita ora", "Guardar partida ahora", "Salvar o jogo agora",
                "Сохранить игру сейчас", "Oyunu şimdi kaydet", "今すぐセーブする", "지금 게임 저장", "立即保存游戏", "立即儲存遊戲",
            },
            ["Save"] = new[]
            {
                "Zapisz", "Speichern", "Sauver", "Salva", "Guardar", "Salvar",
                "Сохранить", "Kaydet", "セーブ", "저장", "保存", "儲存",
            },
            ["Enable skilled and expert workers"] = new[]
            {
                "Włącz uzdolnionych i elitarnych pracowników", "Fachkräfte und Elite-Mitarbeiter aktivieren", "Activer les employés qualifiés et d'élite", "Attiva specialisti e fuoriclasse", "Activar profesionales y especialistas", "Ativar profissionais e especialistas", 
                "Включить квалифицированных и элитных работников", "Yetenekli ve uzman çalışanları etkinleştir", "熟練した従業員とエリート従業員を有効にする", "숙련된 직원과 엘리트 직원 활성화", "启用熟练员工和精英员工", "啟用熟練員工和精英員工",
            },
            ["Expert workers give medicine"] = new[]
            {
                "Elitarni pracownicy podają leki", "Profis geben Medikamente", "Les experts donnent les médicaments", "I fuoriclasse danno le medicine", "Los especialistas dan medicinas", "Especialistas dão remédios",
                "Эксперты дают лекарства", "Uzmanlar ilaç verir", "エキスパートの投薬", "전문가의 투약", "专家员工给药", "專家員工給藥",
            },
            ["Off"] = new[]
            {
                "Wyłączone", "Aus", "Désactivé", "Disattivato", "Desactivado", "Desativado",
                "Выкл.", "Kapalı", "オフ", "끄기", "关闭", "關閉",
            },
            ["Only diagnosed animals"] = new[]
            {
                "Tylko zdiagnozowane", "Nur diagnostizierte Tiere", "Animaux diagnostiqués seulement", "Solo animali diagnosticati", "Solo animales diagnosticados", "Só animais diagnosticados",
                "Только с диагнозом", "Yalnızca teşhisli hayvanlar", "診断済みの動物のみ", "진단된 동물만", "仅已确诊的动物", "僅已確診的動物",
            },
            ["Diagnose and treat"] = new[]
            {
                "Diagnozuj i lecz", "Diagnostizieren und behandeln", "Diagnostiquer et soigner", "Diagnostica e cura", "Diagnosticar y tratar", "Diagnosticar e tratar",
                "Диагноз и лечение", "Teşhis ve tedavi et", "診断して治療", "진단 및 치료", "诊断并治疗", "診斷並治療",
            },
            ["Pets keep outfits"] = new[]
            {
                "Zwierzaki zachowują stroje", "Tiere behalten Outfits", "Les animaux gardent leur tenue", "Gli animali tengono i costumi", "Las mascotas conservan la ropa", "Pets mantêm as roupas",
                "Питомцы остаются в костюмах", "Hayvanlar kıyafetlerini korur", "ペットの衣装を維持", "반려동물 의상 유지", "宠物保留服装", "寵物保留服裝",
            },
            ["Dosage tracker on the notification center"] = new[]
            {
                "Śledzenie dawek w centrum powiadomień", "Dosis-Tracker in Mitteilungen", "Suivi des doses dans les notifications", "Dosi nel centro notifiche", "Control de dosis en notificaciones", "Controle de doses nas notificações",
                "Дозы в центре уведомлений", "Bildirim merkezinde doz takibi", "通知欄に投薬状況を表示", "알림 센터에 투약 현황 표시", "在通知中心显示用药进度", "在通知中心顯示用藥進度",
            },
            ["Bypass building mode rules"] = new[]
            {
                "Ignoruj zasady budowania", "Bauregeln ignorieren", "Ignorer les règles de construction", "Ignora le regole di costruzione", "Ignorar reglas de construcción", "Ignorar regras de construção",
                "Без ограничений строительства", "İnşa kurallarını yok say", "建築ルールを無視", "건설 규칙 무시", "无视建造限制", "無視建造限制",
            },
            ["Bypass animal limit"] = new[]
            {
                "Ignoruj limitu zwierząt", "Tierlimit ignorieren", "Ignorer la limite d'animaux", "Ignora il limite di animali", "Ignorar límite de animales", "Ignorar limite de animais",
                "Без лимита животных", "Hayvan sınırını yok say", "動物の上限を無視", "동물 수 제한 무시", "无视动物数量上限", "無視動物數量上限",
            },
            ["Reuse Tweezers"] = new[]
            {
                "Pęseta wielokrotnego użytku", "Pinzette wiederverwenden", "Pince à épiler réutilisable", "Riusa le pinzette", "Reutilizar pinzas", "Reutilizar pinça",
                "Многоразовый пинцет", "Cımbızı tekrar kullan", "ピンセットを再使用", "핀셋 재사용", "镊子可重复使用", "鑷子可重複使用",
            },
            ["Refill canister at water tanks"] = new[]
            {
                "Napełnianie kanistra przy zbiornikach", "Kanister an Wassertanks füllen", "Remplir le bidon aux réservoirs", "Riempi la tanica alle cisterne", "Rellenar el bidón en los depósitos", "Encher o galão nos reservatórios",
                "Наполнять канистру у баков", "Su depolarında bidon doldur", "水タンクで容器を補充", "물탱크에서 물통 채우기", "可在水箱处装水", "可在水箱處裝水",
            },
            ["Hide main menu ads"] = new[]
            {
                "Ukryj reklamy w menu", "Werbung im Hauptmenü ausblenden", "Masquer les pubs du menu", "Nascondi pubblicità nel menu", "Ocultar anuncios del menú", "Ocultar anúncios do menu",
                "Скрыть рекламу в меню", "Ana menü reklamlarını gizle", "メインメニューの広告を隠す", "메인 메뉴 광고 숨기기", "隐藏主菜单广告", "隱藏主選單廣告",
            },
            ["Refill Canister"] = new[]
            {
                "Napełnij kanister", "Kanister füllen", "Remplir le bidon", "Riempi la tanica", "Rellenar el bidón", "Encher o galão",
                "Наполнить канистру", "Bidonu doldur", "容器を補充", "물통 채우기", "装水", "裝水",
            },
            ["Water Source"] = new[]
            {
                "Źródło wody", "Wasserquelle", "Point d'eau", "Fonte d'acqua", "Fuente de agua", "Fonte de água",
                "Источник воды", "Su kaynağı", "水源", "급수원", "水源", "水源",
            },
            ["can't be empty"] = new[]
            {
                "nie może być puste", "darf nicht leer sein", "ne peut pas être vide", "non può essere vuoto", "no puede estar vacío", "não pode ficar vazio",
                "не может быть пустым", "boş olamaz", "入力してください", "비워 둘 수 없습니다", "不能为空", "不能空白",
            },
            ["invalid character"] = new[]
            {
                "niedozwolony znak", "ungültiges Zeichen", "caractère non valide", "carattere non valido", "carácter no válido", "caractere inválido",
                "недопустимый символ", "geçersiz karakter", "使用できない文字です", "사용할 수 없는 문자", "包含无效字符", "包含無效字元",
            },
            ["no game loaded"] = new[]
            {
                "nie wczytano gry", "kein Spiel geladen", "aucune partie chargée", "nessuna partita caricata", "no hay partida cargada", "nenhum jogo carregado",
                "игра не загружена", "yüklü oyun yok", "ゲームが読み込まれていません", "불러온 게임 없음", "未载入游戏", "尚未載入遊戲",
            },
            ["can't save right now"] = new[]
            {
                "nie można teraz zapisać", "Speichern gerade nicht möglich", "sauvegarde impossible pour le moment", "impossibile salvare ora", "no se puede guardar ahora", "não é possível salvar agora",
                "сейчас нельзя сохранить", "şu anda kaydedilemiyor", "今はセーブできません", "지금은 저장할 수 없음", "当前无法保存", "目前無法儲存",
            },
            ["failed - see log"] = new[]
            {
                "błąd – zobacz log", "fehlgeschlagen – siehe Log", "échec – voir le journal", "non riuscito – vedi log", "falló: ver registro", "falhou – veja o log",
                "ошибка – см. лог", "başarısız – günlüğe bakın", "失敗しました（ログを確認）", "실패 - 로그 확인", "失败，请查看日志", "失敗，請查看記錄檔",
            },
            ["error - see log"] = new[]
            {
                "błąd – zobacz log", "Fehler – siehe Log", "erreur – voir le journal", "errore – vedi log", "error: ver registro", "erro – veja o log",
                "ошибка – см. лог", "hata – günlüğe bakın", "エラー（ログを確認）", "오류 - 로그 확인", "出错，请查看日志", "錯誤，請查看記錄檔",
            },
            ["saved to '{0}' {1}"] = new[]
            {
                "zapisano w „{0}” {1}", "in „{0}“ gespeichert {1}", "enregistré dans « {0} » {1}", "salvato in «{0}» {1}", "guardado en «{0}» {1}", "salvo em “{0}” {1}",
                "сохранено в «{0}» {1}", "'{0}' dosyasına kaydedildi {1}", "「{0}」に保存しました {1}", "'{0}'에 저장됨 {1}", "已保存到“{0}” {1}", "已儲存至「{0}」{1}",
            },
        };
    }
}