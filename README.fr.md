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

![Tableau de bord avec données fictives, répartition des jeux et activité sur sept jours](docs/dashboard-fr.png)

| Fonctionnalités | Actions disponibles |
| --- | --- |
| **Bibliothèque** | Recherchez des jeux à mesure que vous tapez, passez des vignettes à la liste et ajoutez des favoris. |
| **Succès** | Filtrez par rareté, enregistrez vos sélections dans des profils et vérifiez les changements avant de débloquer ou de réinitialiser des succès. |
| **Statistiques** | Suivez les valeurs, modifiez les champs pris en charge et comparez votre progression sur 7 ou 30 jours. |
| **Automatisation** | Ajoutez plusieurs jeux à la file, mettez-la en pause et reprenez automatiquement après un redémarrage d’ASF. |
| **Historique** | Consultez les notifications, comparez jusqu’à 20 sauvegardes par bot et par compte et exportez l’historique en JSON. |
| **Affichage** | Choisissez parmi 14 thèmes et quatre langues et définissez votre page d’accueil. |

## Démarrage rapide

1. Téléchargez le fichier ZIP du plugin ci-dessus. Arrêtez ASF et sauvegardez votre installation actuelle.
2. Décompressez l’archive dans `plugins/ASFAchievementManager/`. Le fichier DLL et le dossier `www/` doivent être au même niveau.
3. Démarrez ASF avec IPC activé. Ouvrez le **tableau de bord** (`/ASFAchievementManager/`) et sélectionnez un bot en ligne.

> [!IMPORTANT]
> Les modifications via SteamKit sont expérimentales et nécessitent une autorisation par jeu. HTTP transmet le mot de passe IPC en clair. Limitez l’accès aux appareils de confiance.

[Guide en allemand](docs/Handbuch.md) · [Historique des versions](CHANGELOG.md) · [Feuille de route](ROADMAP.md)
