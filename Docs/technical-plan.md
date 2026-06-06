# Garage Boss: технический план MVP

## Архитектура

Логика игры разделена на системы: экономика, очередь заказов, ремонтные посты, улучшения, сохранение и UI. `GameManager` только собирает зависимости, запускает загрузку, offline income и сохранение. UI отображает состояние и вызывает публичные методы `GameManager`, но не содержит правил игры.

`CarOrder` является обычной логической C#-сущностью. `ServiceBay` работает с заказом без зависимости от UI, спрайтов или 3D-моделей. Это готовит проект к будущим visual/presenter-компонентам для 3D low poly prefab-ов.

## Основные классы

- `WorkshopBalanceConfig`: ScriptableObject с балансом MVP.
- `GameManager`: инициализация систем, сохранение, offline income, публичные команды для UI.
- `EconomyManager`: деньги, начисление, списание, проверка покупки.
- `UpgradeManager`: уровни, цены и эффекты улучшений.
- `CarQueueManager`: генерация заказов, лимит очереди, выдача первого заказа.
- `WorkshopManager`: отправка заказа из очереди на свободный `ServiceBay`.
- `ServiceBay`: таймер ремонта, завершение заказа, начисление награды.
- `SaveManager`: PlayerPrefs JSON save/load.
- `OfflineIncomeCalculator`: расчет дохода за время отсутствия, лимит 2 часа.
- `UIManager`: runtime Canvas UI и обновление текстов/кнопок.
- `WorkshopVisualController`: placeholder 3D/presenter слой, подписанный на события очереди и мастерской.

## Runtime flow

`SampleScene` содержит `GarageBossRuntime` с `GameManager` и `MVP Canvas`. Если сцена будет очищена, `GameBootstrap` создаст `GameManager` автоматически при загрузке. `UIManager` достраивает Canvas, EventSystem, тексты и кнопки во время Play Mode. `WorkshopVisualBootstrap` создает `WorkshopVisualController`, если он не размещен в сцене вручную.

При старте `GameManager` загружает `SaveData`, применяет уровни улучшений, создает очередь, подготавливает доступные ремонтные посты и начисляет offline income. При покупке `ServiceBaySlots` `WorkshopManager` добавляет второй `ServiceBay`. При покупке улучшения или завершении заказа прогресс сохраняется. При паузе, потере фокуса и выходе игра сохраняет время последнего выхода.

## Расширение

Для новых машин и работ нужно расширить enum-значения и баланс `WorkshopBalanceConfig`. Для будущего 3D слоя следует добавлять отдельные visual/presenter-компоненты, которые подписываются на события менеджеров и отображают состояние через prefab-ы из `Assets/Prefabs/Cars`, `Assets/Prefabs/Workshop`, `Assets/Prefabs/Characters`, `Assets/Prefabs/Environment`, материалы из `Assets/Materials/LowPoly` и модели из `Assets/Models`.

Не следует переносить расчет денег, очереди, ремонта или улучшений в UI/visual-компоненты.

`WorkshopVisualController` уже имеет поля для `carPlaceholderPrefab`, `serviceBayPlaceholderPrefab` и `environmentPlaceholderPrefab`. Если они не назначены, он строит временные объекты из Unity primitives.
