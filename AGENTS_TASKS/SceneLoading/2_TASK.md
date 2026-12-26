# 2. Ресурсы и конфиги

[← GLOBAL_TASK](GLOBAL_TASK.md)

## Решения

- Ассеты загружаются из `Resources`, но только через `IAssetProvider`.
- `StaticDataService` загружает конфиги один раз при запуске. Конфиги лежат в `Assets/Game/Resources/StaticData`.
- Общего `GameConfig` нет, каждый конфиг отвечает за одно: `StartSceneConfig` — первая сцена игры, `PlayerConfig` — префаб мамы.
- Скорость, обзор и другие настройки мамы остаются в её префабе.

## Чек-лист

- [x] Сделать `IAssetProvider`. Если ассета нет, он сообщает путь в ошибке.
- [x] Сделать `StaticDataService` и оба конфига.
- [x] Проверить в Play Mode: конфиги загружаются, первая сцена берётся из `StartSceneConfig`.
