<div align="center">
  <img src="docs/brand/exadious-shield.png" width="136" alt="Exadious">
  <h1>Exadious Achievement Manager</h1>
  <hr width="85%">
  <p>Управляйте достижениями и статистикой Steam для ботов ArchiSteamFarm.</p>
  <p>
    <img alt="v1.1.0" src="https://img.shields.io/badge/v-1.1.0-E8212B?style=for-the-badge&amp;labelColor=1B191A">
    <img alt="ASF 7.0.0.12" src="https://img.shields.io/badge/ASF-7.0.0.12-242122?style=for-the-badge&amp;labelColor=B81721">
    <img alt=".NET 11" src="https://img.shields.io/badge/.NET-11-E8212B?style=for-the-badge&amp;labelColor=1B191A">
  </p>
  <p><strong><a href="https://github.com/Exadious/Exadious-Achievement-Manager/releases/download/v1.1.0/Exadious-Achievement-Manager-1.1.0.zip">1.1.0 · Скачать плагин (.zip)</a></strong> · <a href="https://github.com/Exadious/Exadious-Achievement-Manager/releases/tag/v1.1.0">Описание выпуска</a></p>
  <p><a href="docs/Manual.ru.md">Руководство</a> · <a href="CHANGELOG.ru.md">История версий</a> · <a href="ROADMAP.md">План развития</a></p>
  <p><a href="README.md">English</a> · <a href="README.de.md">Deutsch</a> · <strong>Русский</strong> · <a href="README.fr.md">Français</a></p>
</div>

<p align="center">
  <img src="docs/dashboard-ru.png" width="960" alt="Панель с демонстрационными данными, составом библиотеки и активностью за семь дней">
</p>

## О проекте

Exadious Achievement Manager объединяет библиотеки Steam ваших ботов ArchiSteamFarm в одной веб-панели. Переключайтесь между ботами, чтобы узнать, например, какие достижения в Portal 2 ещё предстоит открыть на каждом аккаунте. После подтверждения расписания ASF продолжит автоматически выполнять задания из очереди, даже если вы закроете браузер.

## Возможности

<p align="left">
  <img width="367" src="docs/features/ru/library.svg" alt="Библиотека — Ищите игры по мере ввода и добавляйте в избранное." title="Библиотека — Искать игры по мере ввода, переключаться между плитками и списком, добавлять игры в избранное.">&nbsp;&nbsp; <img width="367" src="docs/features/ru/achievements.svg" alt="Достижения — Фильтруйте по редкости и проверяйте изменения." title="Достижения — Фильтровать по редкости, сохранять подборки в профилях и проверять изменения перед открытием или сбросом достижений.">
</p>

<p align="left">
  <img width="367" src="docs/features/ru/statistics.svg" alt="Статистика — Сравнивайте прогресс за 7 или 30 дней." title="Статистика — Отслеживать значения, изменять доступные поля и сравнивать прогресс за 7 или 30 дней.">&nbsp;&nbsp; <img width="367" src="docs/features/ru/automation.svg" alt="Автоматизация — Очередь игр возобновляется после перезапуска ASF." title="Автоматизация — Ставить несколько игр в очередь, приостанавливать выполнение и автоматически продолжать после перезапуска ASF.">
</p>

<p align="left">
  <img width="367" src="docs/features/ru/history.svg" alt="История — Сравнивайте копии и экспортируйте историю в JSON." title="История — Читать уведомления, сравнивать до 20 резервных копий для каждого бота и аккаунта, экспортировать историю в JSON.">&nbsp;&nbsp; <img width="367" src="docs/features/ru/appearance.svg" alt="Оформление — Выбирайте из 14 тем и четырёх языков." title="Оформление — Выбирать из 14 тем и четырёх языков, настраивать начальную страницу.">
</p>

## Быстрый старт

Плагин разработан для ArchiSteamFarm 7.0.0.12 (.NET 11). Панель работает через ASF IPC.

> [Переход на EXAAchievementManager](docs/Manual.ru.md#переход-на-exaachievementmanager)

1. Остановите ASF и сохраните копии плагина и каталога config. [Сборка 1.1.0 из исходников](docs/Manual.ru.md#сборка-в-powershell).
2. Уберите старый плагин из пути поиска. Не загружайте обе DLL. Распакуйте новый архив так, чтобы получились следующие пути — `plugins/EXAAchievementManager/EXAAchievementManager.dll`, `plugins/EXAAchievementManager/www/index.html`.
3. Запустите ASF с включённым IPC. Откройте **панель управления** (`/EXAAchievementManager/`) и выберите бота в сети.

## Проверка первой игры

В разделе **Игры** найдите Portal 2 по названию или AppID `620` и откройте **Достижения**. Чтобы получить тот же список через ASF, замените `Demo` именем своего бота.

```text
!ach bot Demo list 620
```

По умолчанию данные Steam доступны только для чтения. Если значение отсутствует, откройте диагностику SteamKit2 в разделе **Статистика**. Неизвестное значение может отличаться от нуля.

> [!IMPORTANT]
> Запись через SteamKit работает в экспериментальном режиме и требует разрешения для каждой игры. HTTP передаёт пароль IPC открытым текстом. Разрешайте доступ только с доверенных устройств. Для изменения статистики в браузере требуется HTTPS или loopback.

---

## Участники

Exadious

<div align="center">

EXADIOUS

BUILDING TOOLS. CREATING EXPERIENCES.

Made with passion by Exadious.

</div>
