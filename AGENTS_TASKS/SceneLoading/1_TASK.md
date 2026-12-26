# 1. Запуск и загрузка сцен

[← GLOBAL_TASK](GLOBAL_TASK.md)

## Решения

- Асинхронность — UniTask.
- `BootstrapScene` первая в списке сборки. После неё сразу загружается `HomeScene`, меню нет.
- Экран загрузки — просто чёрный экран.
- Если нажать Play в открытой сцене, игра остаётся в ней, и все сервисы работают.

## Чек-лист

- [x] Подключить UniTask.
- [x] Сделать корневой `ProjectLifetimeScope` и зарегистрировать в нём общие сервисы, включая `IAudioService`.
- [x] Сделать машину состояний: `BootstrapState`, `LoadSceneState`, `GameplayState`.
- [x] Сделать загрузчик сцен и чёрный экран на время загрузки.
- [x] Добавить `SceneLifetimeScope` в `HomeScene`, `StreetScene` и `ShopScene`.
- [x] Проверить в Play Mode: из `BootstrapScene` открывается `HomeScene`.
- [x] Проверить в Play Mode: переходы дом → улица → магазин → дом проходят без ошибок.
- [x] Проверить в Play Mode: при запуске из `HomeScene` игра остаётся в ней.
