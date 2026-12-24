# Unutulmuş Vadi - İlk Prototip Kurulumu

Bu prototip, Unity sahnesinde geçici primitive modellerle köy meydanı, dört ev, ateş alanı, orman patikası, ağaçlar, dağ sırtı ve taş harabe oluşturur.

## Kurulum
1. Unity Hub ile boş bir **3D Core** proje açın.
2. Depodaki `Assets/Scripts` klasörünü projenin `Assets` klasörüne kopyalayın.
3. Unity'de `Assets/Scenes` altında boş bir sahne açın.
4. Hierarchy'de **Create Empty** seçin, adını `ValleyPrototype` yapın.
5. Bu nesneye `ValleyPrototypeBootstrap` bileşenini ekleyin.
6. Play'e basın. Alan ve geçici oyuncu otomatik oluşturulur.

## Kontroller
- WASD: hareket
- Mouse: kamerayı döndürme
- Sol Shift: koşma
- Space: zıplama
- Escape: fare kilidini aç/kapat

## Önemli
- Bu, sanat varlıkları içermeyen gri-kutu (blockout) prototipidir. Evler, ağaçlar, dağlar ve karakter geçici Unity şekilleridir.
- Hareket kodu Unity'nin eski Input Manager girişlerini kullanır. Yeni projede **Active Input Handling = Both** veya **Input Manager (Old)** seçilmelidir.
- Android dokunmatik joystick ve gerçek karakter/çevre modelleri sonraki aşamada eklenecektir.
- Bu script sahne Play moduna girdiğinde nesneleri üretir; henüz kalıcı bir `.unity` sahnesi dosyası değildir.
