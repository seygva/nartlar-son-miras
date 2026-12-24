# Unity projesini açma ve ilk test

## Proje sürümü
Bu depo Unity 6.3 LTS (6000.3) hedeflenerek düzenlenmiştir. Unity'nin LTS sürümleri uzun süreli destek ve kararlılık için önerilir. İlk açılışta Unity Hub üzerinden **Unity 6.3 LTS** kurun.

## Gerekli modüller
Unity Hub kurulumunda:
- Windows Build Support (Windows için test edilecekse)
- Android Build Support
- Android SDK & NDK Tools
- OpenJDK

## Açma
1. GitHub deposunu ZIP olarak indirin veya bilgisayarda Git ile klonlayın.
2. Unity Hub > Add > Add project from disk ile proje klasörünü seçin.
3. Unity açıldığında paketlerin içe aktarılmasını bekleyin.
4. `Assets/Scenes/ValleyPrototype.unity` sahnesini açın.
5. Play tuşuna basın. Vadi, köy, ateş, harabe, görev NPC'si, taş işareti, oyuncu ve düşman Play modunda oluşturulur.

## İlk test akışı
- Oyuncuyu köy meydanında bul.
- Köy büyüğüne yaklaş, ona bak ve E tuşuyla etkileş.
- Orman patikasını takip ederek harabedeki parlayan işarete git.
- İşarete bakıp E ile incele.
- Köye dön ve köy büyüğüyle tekrar konuş.
- Düşmanın yakınında J veya sol fare ile saldır.

## Kontroller
- WASD: hareket
- Mouse: kamera
- Shift: koş
- Space: zıpla
- E: etkileşim
- J / sol fare: saldır
- Android: sol yön tuşları, sağ KOŞ / VUR / ETKİLEŞ; kamera için ekranın sağ üst/orta bölümünde sürükle.

## APK / Windows derlemesi
Unity Editor açıldıktan sonra üst menüden:
- Android APK: `Nartlar > Build > Android APK`
- Windows: `Nartlar > Build > Windows`

Android APK çıktısı proje klasöründeki `Builds/Android/Nartlar.apk` konumuna yazılır. Windows çıktısı `Builds/Windows/Nartlar.exe` olur. Android derlemesi için Unity Hub'da Android Build Support, Android SDK & NDK Tools ve OpenJDK modülleri kurulu olmalıdır. İlk derlemede Unity platform değiştirirken kısa bir yeniden yükleme yapabilir.

## Önemli
Bu ilk sahne prototip üreticisidir; modeller hâlâ Unity primitive şekilleridir. Unity Editor açılışı, C# derlemesi, Play Mode, Android Build ve gerçek cihaz testi henüz doğrulanmamıştır. İlk açılışta Console hataları görülürse önce bu hatalar düzeltilmelidir.
