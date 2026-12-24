# İlk Test Sahnesini Kurma

1. Unity'de yeni bir 3D sahne açın ve `Assets/Scenes/Valley_Prototype.unity` olarak kaydedin.
2. Bir Plane ekleyin; ölçeğini (8, 1, 8) yapın.
3. Bir Capsule ekleyip adını `Player` yapın, Tag değerini `Player` seçin.
4. Player'a CharacterController, PlayerMovement ve Health ekleyin.
5. Boş GameObject oluşturup `CameraRig` adını verin; ThirdPersonCamera ekleyin.
6. Main Camera'yı ThirdPersonCamera içindeki Camera Transform alanına; Player'ı Target alanına sürükleyin.
7. PlayerMovement içindeki Camera Transform alanına Main Camera'yı verin.
8. Plane çevresine birkaç Cube ekleyerek geçici kayalar/duvarlar oluşturun.
9. Play'e basın.

Not: Bu aşamada geçici Unity primitive objeleri kullanılır. Nihai köy, karakter modeli, animasyon ve çevre sanatları henüz eklenmemiştir.
