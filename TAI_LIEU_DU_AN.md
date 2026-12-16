# Thành Phố Cuối Cùng – Tài liệu dự án

Game hành động 2D màn hình ngang. Engine: Unity 6 (URP 2D, Input System, Timeline, TextMeshPro).
Thứ tự màn: MainMenu → Prologue1 → Prologue2 → Level1 → Level2 → Level3 (boss).

## Điều khiển

| Phím | Tay cầm | Hành động |
|---|---|---|
| A / D, ← / → | Cần trái, D-pad | Di chuyển |
| Space | A / Cross | Nhảy, bấm lần hai để nhảy đôi. Thả sớm thì nhảy thấp |
| S, ↓ | D-pad xuống | Nhảy xuống khỏi bục |
| J | X / Square | Chém, bấm hai lần để ra combo. Dùng được cả khi đang nhảy hoặc rơi |
| K (giữ rồi thả) | Y / Triangle | Sóng kiếm, 15 mana |
| L (giữ rồi thả) | B / Circle | Đại kiếm, 35 mana |
| 1 / 2 | LB / RB | Dùng bình máu / bình mana |
| Esc | Start | Tạm dừng |

Muốn đổi phím: sửa `Scripts/Core/GameInput.cs`.

## Chỉ số người chơi (Prefabs/Player/Player.prefab)

| Chỉ số | Giá trị |
|---|---|
| Máu / Mana | 500 / 100 (tự hồi 1,5 mana mỗi giây) |
| Chém 1 / Chém 2 | 20 / 30, chí mạng 10% x1,75 |
| Sóng kiếm / Đại kiếm | 30 (xuyên mục tiêu) / 125 (diện rộng) |
| Bất tử sau khi trúng đòn | 0,45 giây |
| Túi bình thuốc | Tối đa 5 bình mỗi loại, bắt đầu với 2 máu và 1 mana |

## Chỉ số quái vật (Data/Enemies)

| Quái | Máu | Giáp | Tốc độ (đuổi) | Sát thương | Hồi chiêu | Chống đẩy lùi | Tỉ lệ tinh anh |
|---|---|---|---|---|---|---|---|
| Dơi Bóng Đêm | 45 | 0% | 4 (5,6) | 22 lao tới | 2,6 s | 0% | 6% |
| Quỷ Mảnh Hồn | 140 | 10% | 3 (3,75) | 20 chém | 1,0 s | 30% | 10% |
| Pháp Sư Tử Linh | 90 | 0% | 2,5 | 28 cầu tự dẫn | 2,0 s | 15% | 10% |
| Chúa Tể Màn Đêm (boss) | 1200 | 15% | 4 | 45 chém, 30 sấm, 20 lửa | 2,2 / 8 / 12 s | 100% | – |

- Quái tinh anh: to hơn, ngả màu cam, máu x1,8, sát thương x1,3, dùng bảng rơi đồ riêng.
- Boss dưới 50% máu: tốc độ x1,25, sát thương x1,2, dùng thêm mưa lửa, hồi phép nhanh gấp đôi.

## Vật phẩm rơi (Data/Items)

| Vật phẩm | Tác dụng |
|---|---|
| Bình máu nhỏ / Bình mana nhỏ | Hồi ngay 40 máu / 20 mana khi nhặt |
| Bình máu lớn / Bình mana lớn | Cất vào túi; bấm 1 / 2 để hồi 150 máu / 50 mana |

| Bảng rơi | Máu nhỏ | Mana nhỏ | Máu lớn | Mana lớn |
|---|---|---|---|---|
| Loot_Bat | 25% | 35% | – | – |
| Loot_ShardSoul | 40% (1–2 bình) | 20% | 10% | – |
| Loot_Necromancer | 20% | 45% (1–2 bình) | – | 12% |
| Loot_Elite | 100% (1–2 bình) | 100% (1–2 bình) | 65% | 65% |

Khi người chơi còn dưới 30% máu hoặc mana, tỉ lệ rơi bình tương ứng x1,5.
Vật phẩm tự hút về người chơi trong bán kính 2,5 ô, biến mất sau 25 giây, và nằm lại trên đất nếu đang đầy máu/mana hoặc đầy túi.

## Cấu trúc thư mục

```
Assets/
  Animations/   Player, Enemies
  Art/          Backgrounds, Characters, Environment, Items, Tilesets, UI, VFX
  Audio/        Music, SFX
  Data/         Enemies (chỉ số), Items (bảng rơi đồ), Dialogue, MapGen
  Fonts/        Grenze Gotisch, VT323 (giấy phép OFL, đủ dấu tiếng Việt)
  Prefabs/      Player, Enemies, Items, Rooms, Systems, Environment, UI
  Scenes/       6 màn
  Scripts/      Audio, Combat, Core, Cutscene, Dialogue, Enemies, Environment, Items, MapGen, Player, UI
  Settings/     URP, Input Actions
  Timelines/    Cắt cảnh và Signal
```

## Cách mở rộng

- Thêm quái: nhân bản một prefab trong `Prefabs/Enemies`, tạo `EnemyData` mới (Create > Enemy > Data) và gán vào `EnemyBrain`.
- Chỉnh tỉ lệ rơi đồ: mở file trong `Data/Items`, sửa trực tiếp trên Inspector.
- Thêm màn: kéo prefab `GameUI`, `GameManager`, `AudioManager`, `EventSystem`, `Main Camera`, `Player` vào scene. Tên màn sửa ở `GameUI > LevelTitle`.
- Art pack chưa dùng (goblin, slime, nấm, nền mây...) nằm trong `_KhoAsset/AssetChuaDung.zip`.
