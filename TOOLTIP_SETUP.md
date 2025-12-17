# Інструкція по налаштуванню Tooltip для предметів

## Що потрібно зробити в Unity Editor:

### 1. Створити UI структуру для Tooltip

В сцені де є інвентар (наприклад `SampleScene.unity`), в існуючому Canvas:

1. **Створіть GameObject "ItemTooltip"**
   - ПКМ на Canvas → Create Empty
   - Назвіть його "ItemTooltip"
   - Додайте компонент `ItemTooltip` script

2. **Створіть панель Tooltip**
   - ПКМ на ItemTooltip → UI → Panel
   - Назвіть "TooltipPanel"
   - Налаштуйте:
     - Width: 300
     - Height: 200 (буде автоматично змінюватись)
     - Додайте компонент **Vertical Layout Group**:
       - Padding: Left=10, Right=10, Top=10, Bottom=10
       - Spacing: 5
       - Child Alignment: Upper Left
       - Child Controls Size: Height (увімкнути)
       - Child Force Expand: Height (увімкнути)
     - Додайте компонент **Content Size Fitter**:
       - Vertical Fit: Preferred Size
     - Колір фону (Image): напівпрозорий чорний (R:0, G:0, B:0, A:200)

3. **Створіть текст для назви**
   - ПКМ на TooltipPanel → UI → TextMeshPro - Text
   - Назвіть "ItemNameText"
   - Налаштуйте:
     - Font Size: 18
     - Font Style: Bold
     - Color: Білий або золотий (#FFD700)
     - Alignment: Center
     - Додайте компонент **Layout Element**:
       - Preferred Height: 30

4. **Створіть текст для опису**
   - ПКМ на TooltipPanel → UI → TextMeshPro - Text
   - Назвіть "ItemDescriptionText"
   - Налаштуйте:
     - Font Size: 14
     - Color: Білий
     - Alignment: Upper Left
     - Wrapping: Enabled
     - **ВАЖЛИВО**: В TextMeshPro компоненті увімкніть "Rich Text"
     - Додайте компонент **Layout Element**:
       - Flexible Height: 1

### 2. Підключити компоненти в ItemTooltip script

Виберіть GameObject "ItemTooltip" і в Inspector:

1. **Tooltip Panel** → перетягніть "TooltipPanel"
2. **Item Name Text** → перетягніть "ItemNameText"
3. **Item Description Text** → перетягніть "ItemDescriptionText"
4. **Tooltip Rect Transform** → перетягніть "TooltipPanel" (той самий об'єкт)
5. **Canvas** → перетягніть ваш Canvas
6. **Offset X** → 10 (відступ справа)
7. **Offset Y** → 10 (відступ знизу)

### 3. Переконайтесь що EventSystem існує

- У вашій сцені має бути GameObject "EventSystem"
- Якщо його немає: ПКМ у Hierarchy → UI → Event System

### 4. Перевірте prefab предмета

Відкрийте `Assets/Prefabs/ItemSmall.prefab` та переконайтесь що:
- Є компонент **Image** або інший візуальний компонент
- **НЕ** потрібно додавати ItemUIHandler вручну - він додається автоматично в коді!

## Діагностика проблем

### Якщо tooltip не з'являється:

1. **Перевірте Unity Console** на помилки:
   - "ItemTooltip.Instance is null" - ItemTooltip не в сцені або не ініціалізувався
   - "tooltipPanel is not assigned" - не підключені компоненти в Inspector
   - "Item is null" - проблема з ініціалізацією ItemUIHandler

2. **Перевірте структуру сцени**:
   ```
   Canvas
   ├── ... інші UI елементи
   └── ItemTooltip (з компонентом ItemTooltip.cs)
       └── TooltipPanel (Panel з Image)
           ├── ItemNameText (TextMeshProUGUI)
           └── ItemDescriptionText (TextMeshProUGUI)
   ```

3. **Перевірте EventSystem**:
   - EventSystem має бути в сцені
   - Має компонент Standalone Input Module

4. **Перевірте Canvas**:
   - Render Mode може бути будь-який (Screen Space Overlay працює найкраще)
   - Якщо Screen Space Camera - переконайтесь що камера призначена

### Якщо tooltip з'являється, але текст не форматований:

1. Переконайтесь що в TextMeshProUGUI компонентах увімкнено **"Rich Text"**
2. Перевірте що використовується TextMeshPro, а не звичайний Text

### Якщо tooltip з'являється в неправильному місці:

1. Перевірте що Canvas налаштований правильно
2. Спробуйте змінити значення Offset X та Offset Y
3. Переконайтесь що tooltipRectTransform підключений

## Заповнення описів для предметів

Відкрийте кожен Item asset (Assets/Resources/Items/) і для кожного Skill:

1. Заповніть поле **Effect Description** понятним описом українською
2. Приклади:
   - "Збільшує швидкість руху на 50%"
   - "Дозволяє проходити через воду без штрафу"
   - "Видаляє негативні ефекти з шансом 30%"

Якщо не заповните, система створить автоматичний опис на основі Trigger та Effect.

## Тестування

1. Запустіть гру
2. Відкрийте інвентар/магазин
3. Наведіть мишу на предмет
4. Tooltip має з'явитись біля курсора
5. При русі миші tooltip має рухатись разом з нею
6. При виході миші з предмета tooltip має зникнути

## Додаткова налаштування (опціонально)

### Стилізація

Ви можете змінити:
- Колір фону панелі (TooltipPanel → Image → Color)
- Розміри шрифтів (ItemNameText/ItemDescriptionText → Font Size)
- Кольори тексту
- Padding та Spacing в Layout Group

### Анімація

Можна додати Animator для анімації появи/зникнення tooltip.
