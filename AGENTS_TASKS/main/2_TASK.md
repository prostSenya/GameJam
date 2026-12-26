# 2. Зимняя улица

[← GLOBAL_TASK](GLOBAL_TASK.md)

`StreetScene` собрана из `CityPeople` и выглядит летней. По сюжету сейчас 31 декабря, а мама и дочка скользят на ступеньке у подъезда.

## Уже в проекте

KayKit Holiday Bits 1.0, бесплатная версия, лицензия CC0, [источник](https://kaylousberg.itch.io/holiday-bits). Папка: `Assets/Assets/KayKitHolidayBits/Models`.

- Ёлка: `christmas_tree`, `christmas_tree_decorated`, `christmas_tree_withoutLights`.
- Двор: `snowman_A`, `snowman_B`, `snowball`, `snowball_pile` (горка снежков, не сугроб), `lantern_decorated`.
- Праздничный декор: `wreath`, `mistletoe_A`, `mistletoe_B`, `bell_decorated`, подарки `present_*`.

## Нашлось, но не скачано

| Что | Ассет | Лицензия | Что проверено |
|---|---|---|---|
| Падающий снег | [Cinematic Weather VFX Bundle](https://assetstore.unity.com/packages/package/382428) | Unity Asset Store EULA | Бесплатный, URP, Unity 6000.0.61. Нужен аккаунт Unity |
| Снег на поверхностях | [Free Snow Shader for URP](https://void1gaming.itch.io/free-snow-shader-for-unity-urp) | Свой файл лицензии, прочитать до использования | Можно скачать за 0. Работа в Unity 6 не подтверждена |
| Сосна в снегу | [Pine Tree with Snow](https://poly.pizza/m/17vQv2X5rh) | CC0 | FBX |
| Голое дерево в снегу | [Dead Tree with Snow](https://poly.pizza/m/PILl2nbDNz) | Проверить на странице | Видно только в поиске |
| Сосулька | [Icicle](https://poly.pizza/m/dEz_atLOlje) | CC BY 3.0, автора указать в титрах | OBJ |

Не брать [Winter festive asset pack](https://lucak.itch.io/snowassets): коммерческое использование запрещено.

## Не нашлось

- Отдельный сугроб.
- Наледь на ступеньке.

## Чек-лист

- [x] Скачать KayKit Holiday Bits и добавить его в проект.
- [x] Проверить импорт набора в Unity.
- [ ] Проверить ёлку и двор в сцене. Высота украшенной ёлки 4,2 м: для квартиры уменьшить.
- [ ] Проверить падающий снег в Unity 6000.3.14f1 с URP.
- [ ] Проверить шейдер снега или выбрать другой способ показать снег на земле и крышах.
- [ ] Решить с автором игры, как сделать сугробы и наледь, и добавить их.
- [ ] Заменить или убрать летнюю зелень в `StreetScene`.
- [ ] Проверить улицу днём, в сумерках и вечером.
