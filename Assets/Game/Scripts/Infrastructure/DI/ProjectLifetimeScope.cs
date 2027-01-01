using Game.Scripts.Audio;
using Game.Scripts.Choices;
using Game.Scripts.Infrastructure.AssetManagement;
using Game.Scripts.Infrastructure.SaveLoad;
using Game.Scripts.Infrastructure.SceneManagement;
using Game.Scripts.Infrastructure.StateMachine;
using Game.Scripts.Infrastructure.StateMachine.States;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.Story;
using Game.Scripts.UI;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Scripts.Infrastructure.DI
{
    // Живёт всю игру. Префаб указан в VContainerSettings, поэтому создаётся при запуске любой сцены.
    public class ProjectLifetimeScope : LifetimeScope
    {
        [SerializeField] private LoadingCurtain _loadingCurtain;
        [SerializeField] private GameHud _gameHud;
        [SerializeField] private ScreenFade _screenFade;
        [SerializeField] private ScreenCaption _screenCaption;
        [SerializeField] private ExplanationOverlay _explanationOverlay;
        [SerializeField] private ChoiceMenu _choiceMenu;
        [SerializeField] private QuickTimeEvent _quickTimeEvent;
        [SerializeField] private SettingsScreen _settingsScreen;

        protected override void Configure(IContainerBuilder builder)
        {
            RegisterServices(builder);
            RegisterStateMachine(builder);

            builder.RegisterEntryPoint<GameBootstrapper>();
        }

        private void RegisterServices(IContainerBuilder builder)
        {
            builder.Register<IAssetProvider, ResourcesAssetProvider>(Lifetime.Singleton);
            builder.Register<IStaticDataService, StaticDataService>(Lifetime.Singleton);
            builder.Register<ISaveLoadService, SaveLoadService>(Lifetime.Singleton);
            builder.Register<ISceneLoader, SceneLoader>(Lifetime.Singleton);
            builder.Register<IAudioVolumes, AudioVolumes>(Lifetime.Singleton);
            builder.Register<IAudioService, AudioService>(Lifetime.Singleton);
            builder.Register<IObjectiveSounds, ObjectiveSounds>(Lifetime.Singleton);
            builder.Register<StoryProgress>(Lifetime.Singleton);
            builder.RegisterComponent<ILoadingCurtain>(_loadingCurtain);
            builder.RegisterComponent<IGameHud>(_gameHud);
            builder.RegisterComponent<IScreenFade>(_screenFade);
            builder.RegisterComponent<IScreenCaption>(_screenCaption);
            builder.RegisterComponent<IExplanationOverlay>(_explanationOverlay);
            builder.RegisterComponent<IChoiceMenu>(_choiceMenu);
            builder.Register<IGamePause, GamePause>(Lifetime.Singleton);
            builder.RegisterComponent<IQuickTimeEvent>(_quickTimeEvent);
            builder.RegisterComponent(_settingsScreen);
        }

        private static void RegisterStateMachine(IContainerBuilder builder)
        {
            builder.Register<IStateFactory, StateFactory>(Lifetime.Singleton);
            builder.Register<IGameStateMachine, GameStateMachine>(Lifetime.Singleton);

            builder.Register<BootstrapState>(Lifetime.Singleton);
            builder.Register<LoadSceneState>(Lifetime.Singleton);
            builder.Register<GameplayState>(Lifetime.Singleton);
        }
    }
}
