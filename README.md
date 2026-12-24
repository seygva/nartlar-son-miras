# Nartlar – Son Miras

Çerkes/Adıge mitolojisi ve Nart anlatılarından esinlenen, üçüncü şahıs kameralı açık dünya aksiyon RPG projesi.

## Hedef platformlar
- Windows
- Android

## Mevcut aşama
Bu depo, Unity projesinin ilk kaynak iskeletini içerir. Henüz tamamlanmış oyun veya APK değildir.

## Unity ile açma
Bu depo artık Unity 6.3 LTS proje yapısını, paket manifestini ve açılış sahnesini içerir. Unity Hub'dan Unity 6.3 LTS ve Android Build Support (Android SDK & NDK Tools + OpenJDK) modüllerini kurun. Depoyu klonlayın/ZIP olarak indirin ve Unity Hub > Add ile proje klasörünü açın. `Assets/Scenes/ValleyPrototype.unity` açılış sahnesidir. Ayrıntılı adımlar: `Documentation/05_OPEN_IN_UNITY.md`. APK için Unity menüsünde `Nartlar > Build > Android APK` komutu bulunur.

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
1. Unity Editor derleme ve Play Mode doğrulaması
2. Gerçek 3D karakter, animasyon ve çevre varlıkları
3. Diyalog, görev günlüğü ve kayıt sistemi
4. Savaş dengesi, düşman davranışı ve efektler
5. Kaynaklı Nart mitolojisi ana hikâyesi
6. Android cihaz testi ve APK optimizasyonu


## Güncel prototip kapsamı
- Procedural gri-kutu Unutulmuş Vadi sahnesi
- Köy büyüğü ile başlayan ve taş işaretini inceleyip geri dönerek tamamlanan ilk görev
- Basit yakın dövüş ve takip eden düşman
- Android için temel dokunmatik hareket/koş/zıpla/vur/etkileşim ve sürüklemeli kamera

Kurulum ve görev akışı: [İlk oynanabilir görev dilimi](Documentation/04_FIRST_PLAYABLE_QUEST.md).

**Durum:** Kaynak kodları depoda; Unity Editor derlemesi ve gerçek cihaz testi henüz yapılmadı. Bu depo şu anda hazır APK içermez.
