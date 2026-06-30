# The Forgotten Sword (Unutulmuş Kılıç)

Unity 6 ile geliştirilen, savuşturma (parry) ve karşı saldırı (counter) odaklı 2D pixel-art aksiyon/dövüş oyunu. Oyuncu; piyade, okçu ve bir final boss'una karşı zamanlama temelli bir dövüş sistemiyle savaşır, RPG tarzı stat yükseltmeleriyle gelişir ve diyalog destekli bir hikâye boyunca ilerler.

> Türkçe ve İngilizce dil desteği içerir. Tüm diyaloglar ve menüler çalışma anında TR/EN olarak değiştirilebilir.

**🌍 Dil / Language:** [English](README.md) · **Türkçe**

---

## İçindekiler

- [Özellikler](#özellikler)
- [Teknik Yığın](#teknik-yığın)
- [Mimari](#mimari)
- [Kurulum](#kurulum)
- [Kontroller](#kontroller)
- [Proje Yapısı](#proje-yapısı)

---

## Özellikler

- **Zamanlama tabanlı dövüş** — Hafif, ağır ve alan (AoE) saldırıları; saldırı türleri `CombatResolver` üzerinden karşılaştırılarak **Parry**, **Counter Attack** veya normal **Hit** olarak çözülür.
- **His (game feel) katmanı** — Hit-stop (freeze-frame), kamera sarsıntısı (Cinemachine Impulse), knockback, ekranda yüzen dövüş yazıları (PARRY! / COUNTER! / DODGE!) ve parçacık + ses efektleri.
- **Düşman yapay zekâsı** — Unity Behavior (davranış grafiği) tabanlı piyade, okçu ve boss AI'ları; devriye, algılama, takip (histerezisli vazgeçme menzili) ve saldırı durumları.
- **Takım taktikleri** — Squad sistemi ile piyadelerin kale dizilişi (`BlockingStrategy`) ve kalkan duvarı (`ShieldWallStrategy`) gibi koordineli davranışları.
- **Boss savaşı** — Önceden tasarlanmış kombo dizileri, büyü (AoE) ve zıplama/yere iniş saldırıları, kombo-stun mekaniği.
- **RPG ilerleme** — Stat yükseltme sistemi (can, stamina, hasar vb.) ve XP.
- **Görev sistemi** — Event-driven + ScriptableObject tabanlı, diğer sistemlere doğrudan bağımlı olmayan modüler quest mimarisi.
- **Diyalog** — Yarn Spinner ile yazılmış rehber ve monolog diyalogları.
- **Çift dilli yerelleştirme** — TR/EN; seçim `PlayerPrefs` ile kalıcı, varsayılan sistem dili.
- **Ayarlar menüsü** — Çözünürlük (yenileme hızı dahil), ses ve dil ayarları.
- **Eğitim sahnesi** — Saldırı, savuşturma, dodge, stat yükseltme ve can iksiri kullanımını öğreten interaktif tutorial.

---

## Teknik Yığın

| Alan | Teknoloji |
|------|-----------|
| Motor | Unity **6000.3.10f1** (Unity 6) |
| Render | Universal Render Pipeline (URP) 2D |
| Giriş | Unity Input System |
| Yapay Zekâ | Unity Behavior (davranış grafikleri) |
| Kamera | Cinemachine 3 |
| Diyalog | Yarn Spinner (Unity) |
| Bağımlılık Enjeksiyonu | [Reflex](https://github.com/gustavopsantos/reflex) |
| Async | [UniTask](https://github.com/Cysharp/UniTask) |
| Dil | C# |

---

## Mimari

Proje, gevşek bağlı (loosely coupled) ve genişletilebilir olacak şekilde tasarım desenleri üzerine kuruludur:

- **ScriptableObject-driven veri** — Saldırı stratejileri, kombo dizileri, efekt verileri, görevler ve ödüller birer `ScriptableObject` olarak tutulur; kod değişmeden Inspector'dan yeni içerik üretilebilir.
- **Strategy Pattern** — `AttackStrategy`, `TacticStrategy` gibi soyut tabanlar; piyade/okçu/boss/oyuncu için somut türevler.
- **Event-driven görev sistemi** — `QuestManager` hiçbir oyun sistemine (envanter, yetenek, sahne) doğrudan referans vermez; iletişim yalnızca `GameEventSO` kanalları üzerinden olur.
- **Lazy Singleton'lar** — `EffectManager`, `HitStopManager`, `QuestManager`, `LocalizationManager` gibi yöneticiler ilk erişimde kendilerini otomatik oluşturur (sahneye manuel ekleme gerekmez).
- **Bağımlılık enjeksiyonu** — Player bileşenleri Reflex konteynerine `PlayerInstaller` ile kaydedilir.

---

## Kurulum

### Gereksinimler

- **Unity 6000.3.10f1** (Unity Hub üzerinden bu sürümü kurun)
- Git (bazı paketler git URL'inden çekilir)

### Adımlar

```bash
git clone <repo-url>
cd TheForgottenSword
```

1. Unity Hub'da **Add → Disk'ten Ekle** ile proje klasörünü seçin.
2. Projeyi **6000.3.10f1** sürümüyle açın. İlk açılışta paketler (Reflex, UniTask, Yarn Spinner dahil) otomatik indirilir.
3. `Assets/Scenes/Bootstrap.unity` sahnesini açıp Play'e basın.

> **Not:** `Library/`, `Temp/`, `obj/` gibi klasörler Unity tarafından otomatik üretilir ve sürüm kontrolüne dahil edilmemelidir.

---

## Kontroller

| Tuş | Eylem |
|-----|-------|
| A / D veya ← → | Hareket |
| Space | Zıplama |
| Sol Tık | Hafif saldırı |
| Sağ Tık | Ağır saldırı |
| Q / E | Alan (AoE) saldırısı |
| Shift | Dodge (yuvarlanma) |
| R | Can iksiri kullan |

> Kontroller Input System asset'lerinde tanımlıdır; kesin tuş eşlemeleri için ayarlar menüsüne ve Input Action varlıklarına bakın.

---

## Proje Yapısı

```
Assets/
├── Scripts/
│   ├── Combat/            # Hitbox, CombatResolver, hit-stop, knockback
│   ├── AttackStrategies/  # Oyuncu/piyade/okçu/boss saldırı SO'ları
│   ├── Enemy/             # Düşman AI, animasyon, sağlık
│   │   └── Behaviours/    # Davranış grafiği aksiyonları/koşulları
│   ├── Player/            # Hareket, saldırı, sağlık, iyileştirme
│   ├── TacticStrategies/  # Squad taktikleri (kale dizilişi, kalkan duvarı)
│   ├── Effects/           # EffectManager + EffectData (ses/parçacık)
│   ├── Localization/      # TR/EN yerelleştirme sistemi
│   ├── Question/          # Event-driven görev (quest) sistemi
│   └── Damageable/        # Sağlık tabanı, IDamageable
├── Scenes/
│   ├── Bootstrap.unity    # Giriş noktası
│   ├── MainMenu.unity
│   ├── TutorialScene.unity
│   ├── Levels/            # Level1–3, BossField
│   └── Outro.unity
├── Dialogs/               # Yarn diyalogları + yerelleştirme CSV'leri
├── Resources/Localization/
└── Sounds/                # Efekt verisi asset'leri
```

---

<p align="center"><i>The Forgotten Sword — bir Unity 6 2D aksiyon oyunu</i></p>
