<div align="center">
  <p><a href="README.md">English</a> · <a href="README.de.md">Deutsch</a> · <a href="README.ru.md">Русский</a> · <strong>Français</strong></p>
  <img src="docs/brand/exadious.png" width="136" alt="Exadious">
  <h1>Exadious Achievement Manager</h1>
  <p>Gérez les succès et les statistiques Steam de vos bots ArchiSteamFarm.</p>
  <p>
    <img alt="v1.0.0" src="https://img.shields.io/badge/v-1.0.0-E8212B?style=for-the-badge&amp;labelColor=1B191A">
    <img alt="ASF 7.0.0.12" src="https://img.shields.io/badge/ASF-7.0.0.12-242122?style=for-the-badge&amp;labelColor=B81721">
    <img alt=".NET 11" src="https://img.shields.io/badge/.NET-11-E8212B?style=for-the-badge&amp;labelColor=1B191A">
  </p>
  <p><strong><a href="https://github.com/Exadious/Exadious-Achievement-Manager/releases/download/v1.0.0/Exadious-Achievement-Manager-1.0.0.zip">Télécharger le plugin (.zip)</a></strong> · <a href="https://github.com/Exadious/Exadious-Achievement-Manager/releases/tag/v1.0.0">Notes de version</a></p>
</div>

## Fonctionnalités

- **Bibliothèque.** Recherchez des jeux, filtrez les succès par rareté et suivez votre progression sur les graphiques.
- **File d’attente.** Vérifiez les modifications avant validation, planifiez plusieurs jeux et reprenez après un redémarrage d’ASF.
- **Historique.** Consultez les notifications, comparez les sauvegardes et exportez l’historique au format JSON.

## Démarrage rapide

1. Téléchargez le fichier ZIP du plugin ci-dessus. Arrêtez ASF et sauvegardez votre installation actuelle.
2. Décompressez l’archive dans `plugins/ASFAchievementManager/`. Le fichier DLL et le dossier `www/` doivent être au même niveau.
3. Démarrez ASF avec IPC activé. Ouvrez le **tableau de bord** (`/ASFAchievementManager/`) et sélectionnez un bot en ligne.

> [!IMPORTANT]
> Les modifications via SteamKit sont expérimentales et nécessitent une autorisation par jeu. HTTP transmet le mot de passe IPC en clair. Limitez l’accès aux appareils de confiance.

[Guide en allemand](docs/Handbuch.md) · [Historique des versions](CHANGELOG.md) · [Feuille de route](ROADMAP.md)
