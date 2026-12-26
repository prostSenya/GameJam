# Аудиосервис

Весь звук в игре проигрывай через `IAudioService` (namespace `Game.Scripts.Audio`), не создавай `AudioSource` вручную.

## API

- `PlayOneShot(AudioAsset asset)` — разовый звук. Только категория `SFX`.
- `PlayOneShotAt(AudioAsset asset, Vector3 position, float maxDistance)` — разовый звук в точке сцены. Громкость линейно падает до нуля на `maxDistance`. Только категория `SFX`.
- `PlayMusic(AudioAsset asset)` — зацикленная музыка, заменяет текущую. Только категория `Music`. Повторный вызов с уже играющим ассетом ничего не делает.

Неверная категория или пустой список клипов — `InvalidOperationException`.

## Добавить звук

1. Создай ассет: `Create → Game → Audio → Audio Asset`.
2. Заполни `Category`, `Audio Clips`, `Volume`, `Pitch` и при необходимости `Output Mixer Group`.
3. Передай ассет через `[SerializeField] private AudioAsset _asset;` и вызови сервис.

Если клипов несколько, при каждом запуске выбирается случайный. Музыка зацикливает один выбранный клип, а не весь список.

## Вызов из кода

```csharp
[SerializeField] private AudioAsset _asset;

private IAudioService _audioService;

[Inject]
public void Construct(IAudioService audioService)
{
    _audioService = audioService ?? throw new ArgumentNullException(nameof(audioService));
}

private void Play() => _audioService.PlayOneShot(_asset);
```

## Готовые компоненты

- `ClickSoundButton` — вешается на объект с `Button`, играет `SFX` по клику.
- `MusicStarter` — запускает `Music` в `Start`.

Оба получают сервис через VContainer, поэтому их объекты должны инжектиться: `Auto Inject Game Objects` в `LifetimeScope`, `RegisterComponent` или создание через `IObjectResolver.Instantiate`. Иначе `_audioService` будет `null`.

## Регистрация

Сервис должен быть один на всю игру: он создаёт корневой объект с `DontDestroyOnLoad`. Регистрируй его в корневом `LifetimeScope`:

```csharp
builder.Register<IAudioService, AudioService>(Lifetime.Singleton);
```

Он уже зарегистрирован в [ProjectLifetimeScope](../Infrastructure/DI/ProjectLifetimeScope.cs). В `LifetimeScope` сцен повторно его не регистрируй.

## Чего сервис не умеет

- Останавливать музыку извне: `StopMusic` приватный.
- Менять громкость на лету, ставить на паузу, делать плавные переходы.
- Двигать звук за объектом: `PlayOneShotAt` остаётся в заданной точке, остальные звуки 2D.

Если это понадобится, сначала согласуй расширение `IAudioService` с пользователем.
