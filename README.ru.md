<div align="center">
  <p><a href="README.md">English</a> · <a href="README.de.md">Deutsch</a> · <strong>Русский</strong> · <a href="README.fr.md">Français</a></p>
  <img src="docs/brand/exadious.png" width="136" alt="Exadious">
  <h1>Exadious Achievement Manager</h1>
  <p>Управляйте достижениями и статистикой Steam для ботов ArchiSteamFarm.</p>
  <p>
    <img alt="v1.0.0" src="https://img.shields.io/badge/v-1.0.0-E8212B?style=for-the-badge&amp;labelColor=1B191A">
    <img alt="ASF 7.0.0.12" src="https://img.shields.io/badge/ASF-7.0.0.12-242122?style=for-the-badge&amp;labelColor=B81721">
    <img alt=".NET 11" src="https://img.shields.io/badge/.NET-11-E8212B?style=for-the-badge&amp;labelColor=1B191A">
  </p>
  <p><strong><a href="https://github.com/Exadious/Exadious-Achievement-Manager/releases/download/v1.0.0/Exadious-Achievement-Manager-1.0.0.zip">Скачать плагин (.zip)</a></strong> · <a href="https://github.com/Exadious/Exadious-Achievement-Manager/releases/tag/v1.0.0">Описание выпуска</a></p>
</div>

![Панель с демонстрационными данными, составом библиотеки и активностью за семь дней](docs/dashboard-ru.png)

| Возможности | Что можно делать |
| --- | --- |
| **Библиотека** | Искать игры по мере ввода, переключаться между плитками и списком, добавлять игры в избранное. |
| **Достижения** | Фильтровать по редкости, сохранять подборки в профилях и проверять изменения перед открытием или сбросом достижений. |
| **Статистика** | Отслеживать значения, изменять доступные поля и сравнивать прогресс за 7 или 30 дней. |
| **Автоматизация** | Ставить несколько игр в очередь, приостанавливать выполнение и автоматически продолжать после перезапуска ASF. |
| **История** | Читать уведомления, сравнивать до 20 резервных копий для каждого бота и аккаунта, экспортировать историю в JSON. |
| **Оформление** | Выбирать из 14 тем и четырёх языков, настраивать начальную страницу. |

## Быстрый старт

1. Скачайте ZIP-архив плагина по ссылке выше. Остановите ASF и создайте резервную копию текущей установки.
2. Распакуйте архив в `plugins/ASFAchievementManager/`. Файл DLL и папка `www/` должны находиться в одном каталоге.
3. Запустите ASF с включённым IPC. Откройте **панель управления** (`/ASFAchievementManager/`) и выберите бота в сети.

> [!IMPORTANT]
> Запись через SteamKit работает в экспериментальном режиме и требует разрешения для каждой игры. HTTP передаёт пароль IPC открытым текстом. Разрешайте доступ только с доверенных устройств.

[Руководство на немецком](docs/Handbuch.md) · [История изменений](CHANGELOG.md) · [План развития](ROADMAP.md)
