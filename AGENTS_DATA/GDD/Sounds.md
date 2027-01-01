# Выбранные звуки

[Обзор игры](GeneralGDD.md) · [Настроение](Mood.md) · [Мини-игры](MiniGames.md) · [Открытые вопросы](DesignQuestions.md#звук)

Здесь только утверждённые записи. Готовые файлы лежат в `Assets/Game/Audio`, записи Mixkit — в подпапке `Mixkit`, в git их нет.

| Звук | Запись | Лицензия | Файлы |
|---|---|---|---|
| Нарезание | [Cutting board zucchini 1](https://bigsoundbank.com/cutting-board-zucchini-1-s2068.html) | CC0 | `Cutting/Cutting_1`–`5` |
| Глава закончена | [Achievement bell](https://assets.mixkit.co/active_storage/sfx/600/600-preview.mp3) | Mixkit | `Mixkit/Task_Complete` |
| Шаги по снегу | [Footsteps in snow, kirrifant](https://kirrifant.itch.io/footsteps-in-snow) | CC0 | Файла пока нет |
| Шаги в магазине | [Footsteps on tiles, Sadiquecat](https://freesound.org/people/Sadiquecat/sounds/707249/) | CC0 | Файла пока нет |
| Разбитие яиц | [Egg crack, OpenWindow_2023_Group_14](https://freesound.org/people/OpenWindow_2023_Group_14/sounds/708312/) | CC BY 4.0 | Файла пока нет. Сделать громче, указать автора в титрах |
| Наливание молока | [Water pouring into glass bowl 02, Rudmer_Rotteveel](https://freesound.org/people/Rudmer_Rotteveel/sounds/700353/) | CC0 | Файла пока нет |
| Насыпание муки | [Pouring sugar, davahey](https://freesound.org/people/davahey/sounds/98794/) | CC0 | Файла пока нет |
| Жарка блинов | [Frying eggs on hot pan](https://assets.mixkit.co/active_storage/sfx/121/121-preview.mp3) | Mixkit | `Mixkit/Pancake_Frying_Loop` |
| Завывающий ветер | Все три: [вой в дымоходе](https://bigsoundbank.com/whistling-of-the-wind-2-s0155.html), [свист через окно](https://bigsoundbank.com/whistling-of-the-wind-1-s0147.html), [метель](https://assets.mixkit.co/active_storage/sfx/1153/1153-preview.mp3) | CC0, CC0, Mixkit | `Wind/Wind_Chimney_Loop`, `Wind/Wind_Window_Loop`, `Mixkit/Wind_Blizzard_Loop` |
| Дверь | [Opening and closing light door](https://bigsoundbank.com/opening-and-closing-light-door-s0377.html) | CC0 | `Door/Door_Open_1`–`3`, `Door/Door_Close_1`–`3` |
| Шкаф | [Cupboard](https://bigsoundbank.com/cupboard-s0046.html) | CC0 | `Wardrobe/Wardrobe_Open_1`–`2`, `Wardrobe/Wardrobe_Close_1`–`2` |
| Автомат с игрушками | `Claw_Machine_Free`, ithappy | Unity Asset Store | `ClawMachine/`, записи в `ithappy/Claw_Machine_Free/SFX` |

Все записи, у которых указан файл, подключены к игре.

**Громкость.** Все записи, кроме ветра, приведены к одному уровню: −24 LUFS. Новые записи приводим к нему же. Жарка блинов в игре звучит на 40% тише, чтобы не заглушать маму.

**Ветер.** Дома одновременно и тихо звучат вой в дымоходе и свист через окно. На улице звучит метель.

[Лицензия Mixkit](https://mixkit.co/license/) разрешает использовать звуки в игре без указания автора, но запрещает раздавать сами файлы. Поэтому `.wav` из этой папки исключены из git, а на другой компьютер их нужно переносить вручную.

## Голос мамы

Записи [вступления](Dialogues.md#0-вступление) и эпизодов [«Прятки»](Dialogues.md#1-прятки), [«Яблоко»](Dialogues.md#2-яблоко), [«Блины»](Dialogues.md#3-блины), [«Магазин вдвоём»](Dialogues.md#4-магазин-вдвоём), [«Мусор»](Dialogues.md#5-мусор), [«Оторванная лапка»](Dialogues.md#6-оторванная-лапка), [«Забытая шоколадка»](Dialogues.md#7-забытая-шоколадка), [«Падение»](Dialogues.md#9-падение) и [«Снова дома»](Dialogues.md#10-снова-дома) лежат в `Voice/Mom`.

| Реплика | Файл |
|---|---|
| Так… И куда же моя дочка подевалась? | `00_04_Mom_WhereAreYou` |
| Конечно вижу. Вон твои носочки торчат. | `00_A01_Mom_Socks` |
| Странно… Только что здесь была какая-то маленькая девочка… | `00_B01_Mom_LittleGirl` |
| Ой! Ну и напугала же ты меня! | `00_B03_Mom_Scared` |
| Давай. Только один раз, а то нам ещё блинчики готовить. | `00_06_Mom_OneRound` |
| Раз, два, три, четыре, пять… | `01_01_Mom_Counting` |
| Иду искать! | `01_02_Mom_HereICome` |
| Так… Где бы я спряталась? | `01_03_Mom_Think` |
| Ладно, пойду в другой комнате посмотрю. | `01_04_Mom_PlayAlong` |
| Тут её нет. | `01_05_Mom_EmptySpot` |
| По хихиканью. | `01_06_Mom_Giggle` |
| Беги, беги. Я за тобой. | `01_07_Mom_FollowYou` |
| Будут. До полуночи напечём, обещаю. | `02_01_Mom_Promise` |
| Можно. Только миску мне верни. | `02_02_Mom_ReturnBowl` |
| Первый блин я тебе даже показывать не буду. | `03_01_Mom_FirstPancake` |
| Рано ещё. Пусть подрумянится. | `03_02_Mom_TooSoon` |
| Пора уже. | `03_03_Mom_TimeToFlip` |
| Ой, сейчас сгорит! | `03_04_Mom_AboutToBurn` |
| Ух, поймала. Ты как? | `04_01_Mom_CaughtYou` |
| Попробую. Подсказывай, тебе лучше видно. | `04_02_Mom_GiveItATry` |
| И правда мягкие. Понесёшь? | `04_03_Mom_SoftEars` |
| Я мусор вынесу. | `05_01_Mom_TakingOutTrash` |
| Ух. Теперь и у меня нога поехала. | `05_02_Mom_SlippedToo` |
| Дай посмотрю… Как же нам ему помочь? | `06_01_Mom_Look` |
| Пришьём. Ты пока подержи его за другую лапу. | `06_02_Mom_SewItBack` |
| Сестра, держите пациента за вторую лапу! | `06_03_Mom_Nurse` |
| Какими зашьём? | `06_04_Mom_ThreadColor` |
| Ой, ой… Какие вы одинаковые… | `06_05_Mom_SoAlike` |
| Внутри. Сейчас разог… Ой. Мы же его так и не купили. Я сбегаю. | `07_01_Mom_Forgot` |
| До полуночи вернусь. Обещаю. | `07_02_Mom_Promise` |
| Так… Я ведь с вами ещё не попрощалась. | `07_03_Mom_Door` |
| Зайка, смотри за ней, ладно? | `07_04_Mom_Goodbye` |
| Иди сюда. И ты, ушастый. | `07_05_Mom_Hug` |
| Когда уже возьмутся за эту площадку… Шоколадку хоть не раздавила? | `09_01_Mom_Fall` |
| Я дома! Шоколадку принесла. | `10_01_Mom_Arrival` |
| А кто все эти люди?.. | `10_02_Mom_Strangers` |
| Простите, а где моя дочка? | `10_03_Mom_WhereIsShe` |

## Голос дочки

Записи вступления, эпизодов 1–5 и первой реплики эпизода [«Оторванная лапка»](Dialogues.md#6-оторванная-лапка) лежат в `Voice/Daughter`.

| Реплика | Файл |
|---|---|
| Ма-а-ам! | `Daughter_01_DoorCall` |
| Мам, открой! Я тебе кое-что покажу! | `Daughter_02_OpenDoor` |
| Мам, ты меня видишь? | `Daughter_03_CanYouSeeMe` |
| Ой… Я про них забыла! | `Daughter_04_A_Socks` |
| БУ! | `Daughter_05_B_Boo` |
| Мам, а давай теперь по-настоящему в прятки! | `Daughter_06_PlayHideAndSeek` |
| Тогда закрывай глаза! И не подглядывай! | `Daughter_07_NoPeeking` |
| Ты меня по носкам узнала? | `Daughter_08_Socks` |
| Мам, пойдём яблоки резать! Я первая на кухню! | `Daughter_09_RaceToKitchen` |
| Мам, а блинчики будут мои любимые? С яблоком и шоколадом? | `Daughter_10_FavoritePancakes` |
| Можно с собой к мультикам? | `Daughter_11_Cartoons` |
| Мам, ну миску-то я не съем! | `Daughter_12_Bowl` |
| А я с закрытыми глазами съем! | `Daughter_13_EyesClosed` |
| У меня одна нога сама поехала! | `Daughter_14_Slipped` |
| Мам, смотри, розовый заяц! Достанешь? | `Daughter_15_PinkRabbit` |
| Мам, потрогай уши! | `Daughter_16_Ears` |
| Сама! До самого дома. | `Daughter_17_AllTheWayHome` |
| А мы с зайцем дома! | `Daughter_18_HomeWithBunny` |
| Мам, у него лапа… Я его просто обняла. | `Daughter_19_TornPaw` |
| Смешок: после испуга мамы, у укрытия, в ответ на «Подыграть» и при находке | `Daughter_Giggle` |

## Голос дочери, 80 лет

Запись эпизода [«Снова дома»](Dialogues.md#10-снова-дома) лежит в `Voice/OldDaughter`.

| Реплика | Файл |
|---|---|
| Я так по тебе соскучилась, мама… Это та самая шоколадка? | `10_01_OldDaughter_MissedYou` |
