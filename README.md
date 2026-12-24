# Nartlar – Son Miras

Çerkes/Adıge mitolojisi ve Nart anlatılarından esinlenen, üçüncü şahıs kameralı açık dünya aksiyon RPG projesi.

## Hedef platformlar
- Windows
- Android

## Mevcut aşama
Bu depo, Unity projesinin ilk kaynak iskeletini içerir. Henüz tamamlanmış oyun veya APK değildir.

## Unity ile açma
Bu depo artık Unity 6.3 LTS proje yapısını, paket manifestini ve açılış sahnesini içerir. Unity Hub'dan Unity 6.3 LTS ve Android Build Support (Android SDK & NDK Tools + OpenJDK) modüllerini kurun. Depoyu klonlayın/ZIP olarak indirin ve Unity Hub > Add ile proje klasörünü açın. `Assets/Scenes/ValleyPrototype.unity` açılış sahnesidir. Ayrıntılı adımlar: `Documentation/05_OPEN_IN_UNITY.md`.

## Kontroller (ilk prototip)
- WASD: hareket
- Mouse: kamera
- Shift: koş
- Space: zıpla
- J veya sol fare: saldır
- E: etkileşim
- Android: yön tuşları, koş, zıpla, vur, etkileşim ve sağ tarafta sürükleyerek kamera

## Kültürel doğruluk ilkesi
Nart anlatılarının farklı Adıge/Çerkes derlemelerinde varyantları bulunur. Kaynakla doğrulanmayan yeni olaylar, mitolojik gerçek olarak değil **oyun için özgün kurgu** olarak işaretlenecektir.

## Yol haritası
1. Oynanabilir karakter ve kamera
2. İlk köy/orman test alanı
3. Etkileşim ve görev sistemi
4. Savaş, düşman ve can sistemi
5. Mitoloji araştırması ve ana hikâye
6. Android dokunmatik kontrolleri ve derleme


## Güncel prototip kapsamı
- Procedural gri-kutu Unutulmuş Vadi sahnesi
- Köy büyüğü ile başlayan ve taş işaretini inceleyip geri dönerek tamamlanan ilk görev
- Basit yakın dövüş ve takip eden düşman
- Android için temel dokunmatik hareket/koş/vur/etkileşim kontrolleri

Kurulum ve görev akışı: [İlk oynanabilir görev dilimi](Documentation/04_FIRST_PLAYABLE_QUEST.md).

**Durum:** Kaynak kodları depoda; Unity Editor derlemesi ve gerçek cihaz testi henüz yapılmadı. Bu depo şu anda hazır APK içermez.
