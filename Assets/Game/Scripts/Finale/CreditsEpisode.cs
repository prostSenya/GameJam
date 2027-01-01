using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Infrastructure.StaticData;
using Game.Scripts.UI;
using UnityEngine;

namespace Game.Scripts.Finale
{
    // Титры на чёрном экране. После них игра закрывается.
    public class CreditsEpisode
    {
        private readonly IStaticDataService _staticData;
        private readonly IScreenCaption _screenCaption;

        public CreditsEpisode(IStaticDataService staticData, IScreenCaption screenCaption)
        {
            _staticData = staticData ?? throw new ArgumentNullException(nameof(staticData));
            _screenCaption = screenCaption ?? throw new ArgumentNullException(nameof(screenCaption));
        }

        public async UniTask PlayAsync(CancellationToken cancellationToken)
        {
            FinaleConfig config = _staticData.Finale;

            foreach (string credit in config.Credits)
            {
                await _screenCaption.PlayAsync(credit, config.CreditDuration, cancellationToken);
            }

            Quit();
        }

        private static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
