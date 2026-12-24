# İlk oynanabilir görev dilimi

Bu aşama, gri-kutu vadi sahnesine ilk görev ve temel çatışma döngüsünü ekler. Modeller hâlâ Unity primitive nesneleridir; sanat varlıkları değildir.

## Unity kurulumu
1. Unity Hub'da 3D Core bir proje açın (Unity 2022.3 LTS veya Unity 6 LTS).
2. Depodaki `Assets` klasörünü projenin içine kopyalayın.
3. Boş bir sahne oluşturun.
4. Boş bir GameObject oluşturup adını `ValleyPrototype` yapın.
5. Bu nesneye `ValleyPrototypeBootstrap` bileşenini ekleyin.
6. Project Settings > Player > Active Input Handling ayarını `Both` veya `Input Manager (Old)` yapın.
7. Play'e basın.

## Kontroller (masaüstü prototipi)
- WASD: hareket
- Shift: koş
- Space: zıpla
- E: bakılan NPC/işaret ile etkileşim
- J veya sol fare: yakın dövüş
- Android dokunmatik: sol tarafta yön tuşları; sağ tarafta koş, vur ve etkileşim

## İlk görev: İzlerin Ardında
1. Meydandaki köy büyüğüne yaklaşın ve kamerayı ona çevirin.
2. E tuşuyla konuşup görevi başlatın.
3. Orman patikasındaki vadi yağmacısına karşı savaşabilirsiniz.
4. Harabe alanındaki parlayan taş işaretine yaklaşın, kamerayı işarete çevirin ve E'ye basın.
5. Köye dönüp köy büyüğüyle tekrar konuşarak görevi tamamlayın.

## Teknik notlar
- Görev durumu `QuestManager` tarafından tutulur; oyun oturumu boyunca geçerlidir, henüz kayıt sistemine yazılmaz.
- Etkileşim, kameranın merkezinden çıkan raycast ile çalışır.
- Düşman basit takip/yakın saldırı davranışı kullanır; navmesh, animasyon ve gelişmiş savaş henüz yoktur.
- Dokunmatik arayüz prototip seviyesindedir; Unity Editor masaüstünde görünmez, gerçek Android cihazda denenmelidir.
- Bu sahne Play modunda kodla üretilir. Unity Editor'da açılıp derlenerek test edilmedi; bu nedenle çalıştığı doğrulanmış bir APK değildir.
- Eski Input Manager kullanılır. Yeni Input System tek başına etkinse bu kontroller çalışmaz.
